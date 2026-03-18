# Unity Curve Palette 要件定義書

## 1. 目的

Unity プロジェクト内で `AnimationCurve` をテンプレートとして一元管理し、複数のコンポーネントから再利用できる仕組みを提供する。

本書は、Unity Curve Palette の実装前提、機能要件、データ構造、Editor 拡張の振る舞いを整理し、実装判断とレビューの基準とする。

## 2. 背景

`AnimationCurve` は Unity 標準機能として扱いやすい一方で、同等のカーブを複数箇所に個別設定すると、再利用性や保守性が下がりやすい。

本ライブラリでは `AnimationCurve` 型そのものを拡張するのではなく、`AnimationCurve` を保持する設定アセットと Editor 拡張によって機能を付加する。

以下の課題を解決することを目的とする。

- 同じカーブ設定を複数のコンポーネントで使い回したい
- カーブ調整結果をアセットとして共有したい
- 標準の `AnimationCurve` 利用体験を維持したまま、パレットから適用したい
- コンポーネント上で作成したカーブを、あとから共通パレットへ登録したい

## 3. 想定ユースケース

### 3.1 共通カーブの再利用

開発者は、あらかじめ登録されたカーブを複数の `MonoBehaviour` から共通利用できる。

### 3.2 ローカルカーブとの併用

開発者は、パレット利用が不要な箇所では個別の `AnimationCurve` をローカルに保持できる。

### 3.3 Inspector からの登録

開発者は、Inspector 上で調整した `AnimationCurve` をコンテキストメニュー経由で新しいパレット項目として保存できる。

### 3.4 既存パレット項目の上書き

開発者は、パレット選択用の小窓から既存のパレット項目を選び、対象の `AnimationCurve` へ適用できる。

## 4. 機能要件

### 4.1 パレットデータ管理

- パレットは複数の `AnimationCurve` を保持できる
- 各カーブには名前またはキーを設定できる
- キーの重複入力自体は許可する
- 同一キーが複数存在する場合、設定アセット上で警告表示を行う
- 同一キーが複数存在する場合、選択候補に表示するのは先頭の 1 件のみとする
- パレットデータは `ScriptableObject` ベースの Unity アセットとして保存する
- `ScriptableObject` クラス名は `UnityCurvePaletteConfigData` とする
- 生成されるアセットファイル名は `UnityCurvePaletteConfig.asset` を基本とする
- プロジェクト内で共有可能な形式で保持する
- パレットアセットは生成時および編集時に `PlayerSettings` の `preloadedAssets` へ自動登録される
- パレットは 1 つのみを前提とする
- `Tools/Unity Curve Palette/Create Config Data` メニューから設定アセットを自動生成できる
- 設定アセットが既に存在する場合は、生成に失敗する

### 4.2 ランタイム参照

- ランタイムコードからパレット内のカーブを参照できる
- 利用側は Unity 標準の `AnimationCurve` を利用する
- `UnityCurvePaletteConfigData` からキー指定で `AnimationCurve` を取得する static 関数を提供できる
- 存在しないキーを指定された場合は、Linear カーブを返す

### 4.3 Editor 操作導線

- 利用者は専用の型ではなく、Unity 標準の `AnimationCurve` フィールドを利用する
- `AnimationCurve` に対する操作は、Inspector のコンテキストメニューおよび `PopupWindow` ベースの補助 UI から提供する
- パレット選択 UI でカーブを選択した場合、対象の `AnimationCurve` にその内容を反映する

### 4.4 Save to Palette

- `AnimationCurve` の右クリックメニューから Save to Palette を実行できる
- Save to Palette 実行時は、`PopupWindow` でカーブ名を入力するための小窓を表示する
- 小窓で決定した場合は新規パレット項目として保存する
- 小窓でキャンセルした場合は何も変更しない
- 保存後はパレットアセットを更新し、必要な永続化処理を行う
- パレットから適用されたカーブも、反映後は通常の `AnimationCurve` として編集できる

### 4.5 Apply From Palette

- `AnimationCurve` に対してパレットから適用する操作を実行できる
- Apply From Palette 実行時は、`PopupWindow` でパレット一覧を表示する
- 一覧から選択したカーブを対象の `AnimationCurve` に即時反映する

## 5. 前提

- カーブ利用者は専用型ではなく、Unity 標準の `AnimationCurve` を利用する
- 本ライブラリは `AnimationCurve` を内包する専用データ型を利用者へ要求しない

## 6. データ構造案

### 6.1 `UnityCurvePaletteConfigData`

`ScriptableObject` として実装し、パレットの実体を保持する。

役割:

- 名前またはキーと `AnimationCurve` の対応を保持する
- Editor からの追加、更新、参照先として機能する
- ランタイムから参照しやすい取得経路を提供する
- `PlayerSettings.preloadedAssets` に登録される前提の共有設定アセットとして扱う
- 単一の共有設定アセットとして扱う

保持候補:

- カーブ項目のリスト

### 6.2 `CurvePaletteEntry`

`UnityCurvePaletteConfigData` の内部で保持するカーブ項目情報。

役割:

- 1 件分のカーブ定義を表現する
- カーブ名称と `AnimationCurve` の対応を保持する

保持候補:

- `string curveName`
- `AnimationCurve curve`

## 7. Editor 拡張要件

### 7.1 `AnimationCurve` 用コンテキストメニュー拡張

`AnimationCurve` フィールドに対して、標準 Inspector を置き換えない補助操作を提供する。

必要な振る舞い:

- `AnimationCurve` のコンテキストメニューから Save to Palette を実行できる
- `AnimationCurve` のコンテキストメニューから Apply From Palette を実行できる
- Apply From Palette 実行時はパレット選択用の `PopupWindow` を開ける
- Save to Palette 実行時は名前入力用の `PopupWindow` を開ける
- 選択したカーブのキー情報から対応する `AnimationCurve` を取得し、対象フィールドへ値として反映する
- 設定アセットへのアクセスは、単一パレット前提で内部的に Singleton 的な取得経路を提供する

### 7.2 パレット選択 UI

- 小窓として表示できる
- `UnityCurvePaletteConfigData` に登録されたキー一覧を表示できる
- 一覧から選択したカーブを対象の `AnimationCurve` フィールドへ即時反映できる
- 各項目に Preview 操作用の UI を表示できる
- Preview ボタン押下時に、対象カーブの変化に合わせてスライダーが動作する簡易シミュレーションを表示できる
- Preview の再生時間は固定値とする
- Preview はループ再生する
- ループ再生中は Preview ボタン表示を Stop に切り替え、押下で再生停止できる
- Preview 用スライダーは数値表示を持たない簡易表示とする
- Preview の縦位置計算は、カーブの最小値と最大値を基準にしつつ、値幅が狭い場合は非線形補間で表示レンジを拡張して見やすくする
- スラッシュ区切りキーによる疑似階層表示
- 検索 UI
- 複数カーブを同時再生している場合、時間軸をそろえて比較しやすくする

### 7.3 設定アセットの自動登録

必要な振る舞い:

- `Tools/Unity Curve Palette/Create Config Data` メニューを提供する
- メニュー実行時に `UnityCurvePaletteConfigData` アセットを生成する
- 既存の設定アセットが存在する場合は新規生成せず、失敗として扱う
- パレットアセット生成時に `PlayerSettings.preloadedAssets` へ自動追加する
- パレットアセット編集時にも登録漏れを検知し、自動で再登録する
- 既に登録済みの場合は重複追加しない
- 他の `preloadedAssets` エントリを維持したまま対象アセットのみ追加する
- Editor 拡張側からは単一インスタンスとして参照できる
