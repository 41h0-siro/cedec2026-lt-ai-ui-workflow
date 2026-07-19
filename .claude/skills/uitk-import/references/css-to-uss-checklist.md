# CSS→USS変換チェックリスト

HTML/CSSやFigma MCPのReact+Tailwind出力をUXML/USSへ翻訳する際に頻出する罠。
UXML/USSを書き終えたら必ずこのリストで検査すること。
出典: Unity公式 USS supported properties（https://docs.unity3d.com/6000.3/Documentation/Manual/UIE-USS-SupportedProperties.html）

## レイアウト

- [ ] `display` は `flex` / `none` のみ。**grid・block・inline系は不可** → CSS Gridは入れ子のFlexbox（行コンテナ×列アイテム）に再構成する
- [ ] `position` は `relative` / `absolute` のみ。**fixed / sticky なし** → 画面固定はルート直下のabsoluteで代替
- [ ] 単位は **px と % が中心。em / rem / vh / vw は使えない** → remベースの寸法は px に換算する
- [ ] `float` / `clear` / `z-index` なし（重なり順は描画順＝UXMLの記述順で制御）
- [ ] ボックスモデルがCSS標準と異なる（USS独自の代替ボックスモデル）→ width指定はborder/padding込みで検算する
- [ ] `gap` はUnity 6で対応済みだが、古い書き方の `row-gap`/`column-gap` の効きを確認する

## スタイル値・関数

- [ ] **`var()` を他の関数の内側で使えない**（例: `rgba(var(--c), 0.5)` 不可）→ 合成済みの変数を別途定義する
- [ ] `calc()` 相当の数学演算なし → 計算済みの値を直接書く
- [ ] `border-radius` の楕円ショートハンド（`/` 記法）非対応 → 単一値または4値で書く
- [ ] グラデーション（`linear-gradient`等）は関数としては使えない → 単色化するか、画像/`vector-api`で代替
- [ ] `box-shadow` なし → ぼかし影は9-slice画像か `border` + 半透明要素で擬似的に表現
- [ ] `text-shadow` は `text-shadow` として存在（対応済み）だが挙動差に注意
- [ ] `cursor` はカスタムカーソルとキーワードの併用（フォールバック列挙）不可

## セレクタ・疑似クラス

- [ ] 疑似クラスは `:hover` `:active` `:focus` `:disabled` `:checked` `:selected` `:enabled` `:root` の限定セット。**`:nth-child` `:first-child` `::before/::after` なし** → 装飾用要素はUXMLに実要素として追加する
- [ ] 属性セレクタ・隣接セレクタ（`+` `~`）なし。子孫（半角スペース）と直子（`>`）は使える
- [ ] クラス名はUSSでは `.class-name` 形式。UXML側は `class="class-name"`（複数はスペース区切り）

## インタラクション・演出（変換で失われやすい）

- [ ] **デザインのhover/押下表現を `:hover` / `:active` に写したか**（Reactの `whileTap`・`hover:` 系Tailwindクラスは黙って消えやすい）。例: `.onigiri-button { transition: scale 0.08s ease-out; } .onigiri-button:active { scale: 0.92; }`
- [ ] `transform: scale(...)` はUSSでは独立プロパティ `scale` / `translate` / `rotate` に分解する
- [ ] `transition` の対象プロパティがUSSでanimatableか確認（scale/translate/opacity/色系はOK）
- [ ] `:hover` に `background-color: transparent` 等の**実質無効な定義**を書いていないか（変換の形骸化を検知する）
- [ ] SendEvent検証では `:active` は見えない → 押下演出は人間レビュー項目として明記する
- [ ] **絵文字はそのまま使ってよい**（システムの絵文字フォントでカラー描画される。Unity 6 / macOSで実機検証済み）。豆腐化すると思い込んで図形・画像に代替しない。字形バリアント注意（`⚙️`=U+FE0F付きを使う）

## その他の挙動差

- [ ] **`opacity` の親子合成がCSSと異なる**（親50%×子50%でも子越しに親は見えない）→ 透過の重ねで表現している部分は実機確認必須
- [ ] フォント指定は `-unity-font-definition` / `-unity-font`。`font-family` は存在しない → 日本語はプロジェクトのフォントアセットを明示
- [ ] `white-space` / `overflow` の対応値はサブセット。テキスト折返しは `white-space: normal` + 幅指定で確認
- [ ] 背景画像は `background-image: url("project://...")` または `resource()`。外部URLは不可
- [ ] transition/animationは対応済みだが対応プロパティが限定的 → 使う前に公式のanimatable一覧を確認

## UXML側の注意

- [ ] ルートは `<ui:UXML xmlns:ui="UnityEngine.UIElements">`。HTML要素（div/span/button）は存在しない → `<ui:VisualElement>` `<ui:Label>` `<ui:Button>` 等に置換
- [ ] インラインstyleは `style="..."` で書けるが、原則USSクラスに寄せる
- [ ] `<img>` 相当は `<ui:Image>` または `background-image` 付きVisualElement
- [ ] input系は `<ui:TextField>` `<ui:Toggle>` `<ui:Slider>` `<ui:DropdownField>` 等
- [ ] Style参照は `<Style src="..."/>`（UI Builderで保存すると `project://database/...` 形式になる。手書き時は相対パスでも可）
