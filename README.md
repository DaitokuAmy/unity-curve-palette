# Unity Curve Palette

`AnimationCurve` をプロジェクト内で共有、再利用するための Unity ライブラリです。  
設定アセットにカーブをまとめて管理し、Inspector 上の `AnimationCurve` からコンテキストメニュー経由で保存と適用を行えます。

![Config Inspector](docs/img/unity_curve_palette_config_inspector.png)

## Features

- `UnityCurvePaletteConfigData` に `AnimationCurve` を名前付きで保存
- `UnityCurvePaletteConfigData` から Tween Preset を直接追加可能
- `Tools/Unity Curve Palette/Create Config Data` から設定アセットを生成
- 設定アセットは `PlayerSettings.preloadedAssets` に自動登録
- `AnimationCurve` の右クリックメニューから `Apply From Palette` / `Save To Palette` を実行
- Apply ウィンドウ上でカーブ一覧、検索、Preview を確認しながら適用
- 重複キーは許可しつつ、設定アセット Inspector 上で警告表示
- ランタイムでは `CurvePalette.GetCurve("name")` で取得可能
- 存在しないキー指定時は安全に Linear カーブを返す

## Requirements

- Unity `6000.0` 以降

## Installation

### Install via Package Manager

1. Unity の `Window > Package Manager` を開く
2. `+` ボタンから `Add package from git URL...` を選ぶ
3. 以下を入力してインストールする

```text
https://github.com/DaitokuAmy/unity-curve-palette.git?path=/Packages/com.daitokuamy.unitycurvepalette
```

バージョンを指定する場合は末尾にタグを付けます。

```text
https://github.com/DaitokuAmy/unity-curve-palette.git?path=/Packages/com.daitokuamy.unitycurvepalette#1.0.0
```

### Install via manifest.json

`Packages/manifest.json` の `dependencies` に以下を追加します。

```json
{
  "dependencies": {
    "com.daitokuamy.unitycurvepalette": "https://github.com/DaitokuAmy/unity-curve-palette.git?path=/Packages/com.daitokuamy.unitycurvepalette"
  }
}
```

## Setup

### 1. Config Data を作成

Unity メニューの `Tools > Unity Curve Palette > Create Config Data` を実行します。  
`UnityCurvePaletteConfig.asset` が生成され、`preloadedAssets` へ自動登録されます。

同名の設定アセットが既に存在する場合は、新規作成に失敗します。

### 2. カーブを登録

作成した `UnityCurvePaletteConfigData` を開き、`Entries` にカーブを追加します。  
`CurveName` が重複している場合は Inspector 下部に警告が表示されます。

![Config Inspector](docs/img/unity_curve_palette_config_inspector.png)

### 3. Tween Preset から追加

`UnityCurvePaletteConfigData` の Inspector では `Add Tween Preset` から、代表的な Tween カーブを直接追加できます。  
追加されたエントリは `Tween/...` の階層名で保存され、そのまま通常の `AnimationCurve` として編集できます。

![Tween Preset](docs/img/unity_curve_palette_config_tween_preset.png)

## Editor Workflow

### Save To Palette

1. Inspector 上の `AnimationCurve` を右クリック
2. `Save To Palette` を選択
3. 表示された小ウィンドウで `Curve Name` を入力
4. `Save` で設定アセットへ登録

![Save Window](docs/img/unity_curve_palette_save.png)

### Apply From Palette

1. Inspector 上の `AnimationCurve` を右クリック
2. `Apply From Palette` を選択
3. 一覧からカーブを確認し、対象の `CurveField` をクリックして適用

Apply ウィンドウでは検索、Preview、Preview インジケータを利用できます。

![Context Menu](docs/img/animation_curve_menu.png)

![Apply Window](docs/img/unity_curve_palette_apply.png)

## Runtime Usage

```csharp
using UnityEngine;
using UnityCurvePalette;

public sealed class CurvePaletteExample : MonoBehaviour
{
    [SerializeField] private AnimationCurve _curve;

    private void Awake()
    {
        _curve = CurvePalette.GetCurve("UI/FadeIn");
    }
}
```

### Runtime API

```csharp
public static class CurvePalette
{
    public static AnimationCurve GetCurve(string curveName);
}
```

- `GetCurve(string curveName)`
  - 指定名のカーブを返す
  - 一致するカーブが存在しない場合は Linear カーブを返す

## Notes

- `AnimationCurve` 自体を拡張するのではなく、Editor 拡張と設定アセットで運用する
- `Apply From Palette` では重複キーのうち先頭の 1 件のみを選択候補として扱う
- `Save To Palette` は新規エントリ追加として保存される

## License

This project is licensed under the MIT License. See `LICENSE.md` for details.
