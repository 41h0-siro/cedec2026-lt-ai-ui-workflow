using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UIElements.Experimental;

namespace CedecClicker
{
    /// <summary>
    /// UI Toolkit製おにぎりクリッカー画面とゲーム状態をつなぐコントローラ。
    /// ショップ行はUXMLではなくコードで生成する。
    /// クリック/購入の演出（弾む・+1浮遊・米粒パーティクル・行の発光）もここで実装する。
    /// </summary>
    [RequireComponent(typeof(UIDocument))]
    public class ClickerScreenController : MonoBehaviour
    {
        private readonly ClickerGameState _state = new();
        private readonly List<ShopRow> _shopRows = new();

        private Label _onigiriCountLabel;
        private Label _rateLabel;
        private Button _onigiriButton;
        private VisualElement _onigiriGlyph;
        private VisualElement _fxLayer;
        private ClickerSePlayer _se;

        private class ShopRow
        {
            public VisualElement Root;
            public Button BuyButton;
            public Label CostLabel;
            public Label OwnedLabel;
        }

        private void OnEnable()
        {
            // シーン側の設定を不要にするため実行時に自動追加する
            _se = GetComponent<ClickerSePlayer>();
            if (_se == null)
            {
                _se = gameObject.AddComponent<ClickerSePlayer>();
            }

            VisualElement root = GetComponent<UIDocument>().rootVisualElement;

            _onigiriCountLabel = root.Q<Label>("onigiri-count");
            _rateLabel = root.Q<Label>("rate-label");
            _onigiriButton = root.Q<Button>("onigiri-button");
            _onigiriGlyph = root.Q<VisualElement>("onigiri-glyph");
            _fxLayer = root.Q<VisualElement>("fx-layer");
            _onigiriButton.clicked += OnOnigiriClicked;

            BuildShop(root.Q<VisualElement>("shop-list"));
            RefreshAll();
        }

        private void OnDisable()
        {
            if (_onigiriButton != null)
            {
                _onigiriButton.clicked -= OnOnigiriClicked;
            }
        }

        private void Update()
        {
            _state.Tick(Time.deltaTime);
            RefreshAll();
        }

        private void OnOnigiriClicked()
        {
            _state.Click();
            _se.PlayClick();
            RefreshAll();
            PlayClickFx();
        }

        private void OnBuyClicked(int upgradeIndex)
        {
            if (_state.TryBuy(upgradeIndex))
            {
                _se.PlayBuy();
                RefreshAll();
                FlashRow(_shopRows[upgradeIndex].Root);
            }
            else
            {
                // 現UIは購入不可時ボタンを無効化しているため通常到達しないが、
                // AI生成UIに差し替えた際の保険として失敗SEを鳴らす
                _se.PlayFail();
            }
        }

        private void BuildShop(VisualElement shopList)
        {
            shopList.Clear();
            _shopRows.Clear();

            for (int i = 0; i < UpgradeCatalog.All.Count; i++)
            {
                int index = i;
                UpgradeDefinition definition = UpgradeCatalog.All[i];

                var row = new VisualElement();
                row.AddToClassList("shop-row");

                // 左: アイコン + 品名
                var nameGroup = new VisualElement();
                nameGroup.AddToClassList("shop-name-group");

                var iconLabel = new Label(definition.Emoji);
                iconLabel.AddToClassList("shop-icon");

                var nameLabel = new Label(definition.DisplayName);
                nameLabel.AddToClassList("shop-name");

                nameGroup.Add(iconLabel);
                nameGroup.Add(nameLabel);

                // 中: 所持数 / コスト（縦積み・右寄せ）
                var stats = new VisualElement();
                stats.AddToClassList("shop-stats");

                var ownedLabel = new Label("所持 0");
                ownedLabel.AddToClassList("shop-owned");

                var costLabel = new Label();
                costLabel.AddToClassList("shop-cost");

                stats.Add(ownedLabel);
                stats.Add(costLabel);

                // 右: 購入ボタン
                var buyButton = new Button(() => OnBuyClicked(index)) { text = "購入" };
                buyButton.AddToClassList("shop-buy");

                row.Add(nameGroup);
                row.Add(stats);
                row.Add(buyButton);
                shopList.Add(row);

                _shopRows.Add(new ShopRow
                {
                    Root = row,
                    BuyButton = buyButton,
                    CostLabel = costLabel,
                    OwnedLabel = ownedLabel,
                });
            }
        }

        private void RefreshAll()
        {
            _onigiriCountLabel.text = $"🍙 おにぎり: {FormatNumber(_state.Onigiri)}";
            _rateLabel.text = $"毎秒 {FormatNumber(_state.OnigiriPerSecond)} 個";

            for (int i = 0; i < _shopRows.Count; i++)
            {
                ShopRow row = _shopRows[i];
                row.OwnedLabel.text = $"所持 {_state.GetOwnedCount(i)}";
                row.CostLabel.text = $"🍙 {FormatNumber(_state.GetCurrentCost(i))}";
                row.BuyButton.SetEnabled(_state.CanBuy(i));
            }
        }

        // ---- 演出 ----

        private void PlayClickFx()
        {
            BounceOnigiri();
            Vector2 center = OnigiriCenterInFx();
            SpawnFloatingPlusOne(center);
            SpawnRiceParticles(center);
        }

        /// <summary>おにぎりだけをクネッと縮めて戻す（皿は動かさない）。</summary>
        private void BounceOnigiri()
        {
            if (_onigiriGlyph == null) return;
            _onigiriGlyph.style.scale = new Scale(new Vector2(0.84f, 0.84f));
            _onigiriGlyph.schedule
                .Execute(() => _onigiriGlyph.style.scale = new Scale(Vector2.one))
                .StartingIn(90);
        }

        private Vector2 OnigiriCenterInFx()
        {
            if (_fxLayer == null || _onigiriButton == null) return Vector2.zero;
            Rect wb = _onigiriButton.worldBound;
            return _fxLayer.WorldToLocal(new Vector2(wb.center.x, wb.center.y));
        }

        /// <summary>押した位置から「+1」が上に浮いてフェードアウト。</summary>
        private void SpawnFloatingPlusOne(Vector2 center)
        {
            if (_fxLayer == null) return;

            var label = new Label("+1");
            label.AddToClassList("plus-one");
            label.pickingMode = PickingMode.Ignore;

            float startX = center.x - 40f + Random.Range(-24f, 24f);
            float startY = center.y - 150f;
            label.style.left = startX;
            label.style.top = startY;
            _fxLayer.Add(label);

            label.experimental.animation
                .Start(0f, 1f, 640, (e, t) =>
                {
                    label.style.top = startY - 130f * t;
                    label.style.opacity = 1f - t;
                })
                .OnCompleted(() => label.RemoveFromHierarchy());
        }

        /// <summary>押下時に白い米粒がポンと放射状に飛び散る。</summary>
        private void SpawnRiceParticles(Vector2 center)
        {
            if (_fxLayer == null) return;

            const int count = 8;
            for (int i = 0; i < count; i++)
            {
                var grain = new VisualElement();
                grain.AddToClassList("rice-grain");
                grain.pickingMode = PickingMode.Ignore;

                float angle = (360f / count) * i + Random.Range(-16f, 16f);
                float rad = angle * Mathf.Deg2Rad;
                float distance = Random.Range(120f, 190f);
                float sx = center.x;
                float sy = center.y;
                float dx = Mathf.Cos(rad) * distance;
                float dy = Mathf.Sin(rad) * distance;
                float spin = Random.Range(-120f, 120f);

                grain.style.left = sx;
                grain.style.top = sy;
                _fxLayer.Add(grain);

                grain.experimental.animation
                    .Start(0f, 1f, 480, (e, t) =>
                    {
                        // 少し上に膨らんでから落ちる放物線
                        float arc = -40f * Mathf.Sin(t * Mathf.PI);
                        grain.style.left = sx + dx * t;
                        grain.style.top = sy + dy * t + arc;
                        grain.style.opacity = 1f - t;
                        grain.style.rotate = new Rotate(spin * t);
                        float s = 1f - 0.35f * t;
                        grain.style.scale = new Scale(new Vector2(s, s));
                    })
                    .OnCompleted(() => grain.RemoveFromHierarchy());
            }
        }

        /// <summary>購入成功した行を一瞬光らせて弾ませる。</summary>
        private void FlashRow(VisualElement row)
        {
            if (row == null) return;
            row.AddToClassList("shop-row-flash");
            row.schedule
                .Execute(() => row.RemoveFromClassList("shop-row-flash"))
                .StartingIn(200);
        }

        private static string FormatNumber(double value)
        {
            if (value >= 1_000_000) return (value / 1_000_000).ToString("0.##") + "M";
            if (value >= 10_000) return (value / 1_000).ToString("0.##") + "K";
            if (value < 10) return value.ToString("0.#");
            return System.Math.Floor(value).ToString("0");
        }
    }
}
