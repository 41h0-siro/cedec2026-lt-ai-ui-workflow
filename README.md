# cedec2026-lt-ai-ui-workflow — デザインセンス皆無でもいい感じの画面を素早く作れた話

CEDEC 2026 ショートセッション「デザインセンス皆無でもClaude Code × Figma × unity-cli-loop × UITKでいい感じの画面を素早く作れた話」の付属リポジトリです。
**Claude Code × Figma Make × Figma Dev Mode MCP × unity-cli-loop（uLoopMCP） × UI Toolkit** のワークフローで制作した、1画面のミニゲーム「おにぎりクリッカー」をそのまま公開しています。

## LTスライド

発表スライドはブラウザでそのまま閲覧できます → **https://41h0-siro.github.io/cedec2026-lt-ai-ui-workflow/**

## Before / After

| Before（仮UI: `Before.unity`） | After（AIワークフロー適用後: `After.unity`） |
|---|---|
| ![Before](docs/images/before.png) | ![After](docs/images/after.png) |

機能（クリック・自動生産・ショップ購入）は両者とも同じです。見た目だけをAIワークフローで作り込みました。

## 中身

- `CEDEC_Unity/` — LTデモを制作したUnityプロジェクト（Unity 6000.4.5f1 / URP）
  - `Assets/_Project/UI/` — UXML/USS。`ClickerScreenAI.*` が**AIワークフローで作った完成版**、`ClickerScreen.*` は適用前の仮UI
  - `Assets/_Project/Scripts/Clicker/` — ゲームロジックとUI結線
  - `Assets/_Project/Scenes/` — `After.unity`（完成版） / `Before.unity`（仮UI）
  - `.claude/skills/` — Unity操作用スキル群（uloop-*）＋ UI Toolkit知見スキル（Unity側の作業ではこちらが使われます）
- `.claude/skills/` — ワークフローの中核スキル
  - `figma-make-prompt` — 要件壁打ち→Figma Make投入プロンプト生成
  - `uitk-import` — Figma MCP出力→UXML/USS変換→Unity配置→スクショ検証

**Claude Codeを使わない方へ**: 各スキルの `SKILL.md` は人間がそのまま読める手順書・ノウハウ集です。ワークフローの詳細を知りたい場合はまず `.claude/skills/figma-make-prompt/SKILL.md` と `.claude/skills/uitk-import/SKILL.md` を読んでみてください。

## ワークフロー概要

1. **Claude Codeで要件壁打ち** → Figma Make向けプロンプトを生成（`figma-make-prompt`）
2. **Figma Make** で画面デザインを生成・修正
3. **Figma Dev Mode MCP** でデザインをClaude Codeに取り込み
4. **UXML/USSへ翻訳** してUnityに配置（`uitk-import`）
5. **uLoopMCPでコンパイル・スクショ取得→自己修正ループ**（最後は人間レビュー）

Claude Codeへの話しかけ方の例: 「Figma用のプロンプトを作りたい」→ `figma-make-prompt` が起動 / 「このFigmaデザインをUnityに取り込んで」→ `uitk-import` が起動します。

## セットアップ

1. **Unity 6000.4.5f1** で `CEDEC_Unity/` を開く（uLoopMCPはmanifest経由で自動取得）
2. シーン `Assets/_Project/Scenes/After.unity` を再生 → おにぎりクリッカーが動きます（`Before.unity` は仮UI版）
3. AIワークフローを試す場合: **Claude Code** をリポジトリルートで起動（Node.js必須）
4. uLoopMCPの接続: Unityメニュー `Window > uLoopMCP`（uLoopMCPパッケージが提供するウィンドウ）からサーバーを起動し、
   `npx --yes uloop-cli@2.2.0 <cmd> --project-path CEDEC_Unity` 形式で操作（詳細は各 `uloop-*` スキル参照）
5. **Figma Dev Mode MCP** を使う場合はFigmaデスクトップアプリのMCPサーバーを有効化

> **Note**: `CEDEC_Unity/.uloop/settings.permissions.json` は安全側（Restricted / サードパーティツール無効）にしてあります。動的コード実行で高度な操作が必要な場合のみ、リスクを理解した上で変更してください。

## 動作確認環境

macOS / Unity 6000.4.5f1 / uLoopMCP（uloop-cli 2.2.0） で実機検証済み。

## ライセンス

本リポジトリ本体は [MIT License](LICENSE)。
同梱している第三者素材（uloopスキル群・unity-ui-toolkitスキル・M PLUS Rounded 1cフォント）のライセンスは [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md) を参照してください。
