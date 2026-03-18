# Unity Curve Palette クラス一覧

この文書は、[unity-curve-palette-implementation-spec.md](/d:/GitHub/Private/unity-curve-palette/docs/specs/unity-curve-palette-implementation-spec.md) をもとに、実装時に生成予定の主なクラスを整理したものである。

## 1. Runtime

### 1.1 `UnityCurvePaletteConfigData`

- 種別: `ScriptableObject`
- 役割: パレット全体の設定アセット本体
- 主な責務:
  - `CurvePaletteEntry` の一覧を保持する
  - キー重複の検出対象となるデータを保持する
  - キー指定で `AnimationCurve` を取得する static 関数の参照元となる
  - `PlayerSettings.preloadedAssets` に登録される共有設定アセットとして扱う
  - `OnValidate` や `Awake` を用いて `preloadedAssets` への自己登録状態を確認する

### 1.2 `CurvePaletteEntry`

- 種別: `UnityCurvePaletteConfigData` 内部クラス、または関連データ型
- 役割: 1 件分のカーブ情報を保持する
- 主な責務:
  - `curveName` を保持する
  - `AnimationCurve` を保持する
  - 一覧表示、検索、適用時の最小単位になる

### 1.3 `UnityCurvePalette`

- 種別: static クラス
- 役割: ランタイムおよび Editor から利用する取得用 API 窓口
- 主な責務:
  - 単一の `UnityCurvePaletteConfigData` を解決する
  - キー指定で `AnimationCurve` を返す
  - 存在しないキー指定時に Linear カーブを返す

## 2. Editor

### 2.1 `UnityCurvePaletteConfigDataCreator`

- 種別: Editor 用 static クラス
- 役割: `Tools/Unity Curve Palette/Create Config Data` メニューの提供
- 主な責務:
  - `UnityCurvePaletteConfigData` アセットを生成する
  - 既存アセットの有無を確認する
  - 既に存在する場合は生成失敗として扱う
  - 生成後に必要な初期化処理を行う

### 2.2 `UnityCurvePaletteConfigDataEditor`

- 種別: `UnityEditor.Editor`
- 役割: `UnityCurvePaletteConfigData` 用 Inspector 拡張
- 主な責務:
  - `CurvePaletteEntry` 一覧を編集する
  - キー重複時に警告表示を行う
  - 選択候補に採用される先頭エントリと、除外対象になる重複エントリを視覚的に分かりやすくする

### 2.3 `AnimationCurveContextMenuExtension`

- 種別: Editor 用拡張クラス
- 役割: `AnimationCurve` のコンテキストメニューに操作を追加する
- 主な責務:
  - `Save to Palette` を提供する
  - `Apply From Palette` を提供する
  - 対象の `AnimationCurve` を補助 UI へ受け渡す

### 2.4 `ApplyFromPalettePopup`

- 種別: `PopupWindowContent` または同等の Popup 用クラス
- 役割: パレットからカーブを選んで適用する小窓
- 主な責務:
  - カーブ一覧を表示する
  - スラッシュ区切りキーによる疑似階層表示を行う
  - 検索 UI を提供する
  - 選択したカーブを対象の `AnimationCurve` に即時反映する

### 2.5 `CurvePalettePreviewController`

- 種別: Editor 用 utility クラス
- 役割: プレビュー状態の管理
- 主な責務:
  - Preview と Stop の状態を管理する
  - 固定時間のループ再生を管理する
  - 複数プレビュー時の時間軸をそろえる
  - スライダー表示用の進行値を計算する

### 2.6 `SaveToPalettePopup`

- 種別: `PopupWindowContent` または同等の Popup 用クラス
- 役割: カーブ名を入力してパレットへ保存する小窓
- 主な責務:
  - カーブ名入力 UI を表示する
  - 決定時に新規エントリを保存する
  - キャンセル時に何も変更しない

## 3. 補足

- クラス名は現時点の仮称を含む
- 実装時に Unity の API 制約に合わせて分割や統合が発生する可能性がある
- 特に `AnimationCurve` コンテキストメニュー拡張の実現方法は、着手時に Unity の実装方式を確認しながら確定する
