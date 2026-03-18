# Specs

このディレクトリには、Unity Curve Palette の仕様書を配置する。

## 目的

- 実装前にライブラリの責務、公開 API、データ構造、Editor 拡張の振る舞いを明文化する
- 実装中やレビュー時に、設計意図と判断基準を参照できる状態にする
- 将来の機能追加や仕様変更時に、互換性と変更理由を追跡しやすくする

## 文書一覧

- `unity-curve-palette-implementation-spec.md`
  - Unity Curve Palette の実装仕様
  - `UnityCurvePaletteConfigData`、`CurvePaletteEntry`、Editor 拡張要件などをまとめる
- `unity-curve-palette-class-structure.md`
  - Unity Curve Palette の生成予定クラス一覧
  - Runtime と Editor の責務分割、および主要クラスの役割をまとめる

## 運用方針

- 仕様変更を伴う実装では、必要に応じて実装前または同時に仕様書を更新する
- クラス名、API 名、ファイル構成が変わった場合は、関連する記述を追従更新する
- 実装詳細ではなく、設計判断に必要な前提と振る舞いを優先して記述する
