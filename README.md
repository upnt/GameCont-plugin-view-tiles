# GameCont プラグイン: タイル

[GameCont](https://github.com/upnt/GameCont) のプラグインです。小さな画像をすき間なく並べ、一度にたくさんのゲームを表示します。大きさを変えられます。

GameCont の「プラグイン」からインストールできます。

## 開発

.NET 10 SDK が必要です。

```powershell
dotnet build src -c Release -t:PackPlugin   # artifacts/ に zip を作る
```

できた zip は、GameCont の「プラグイン」→「ファイルから追加...」で試せます。

## リリース

1. `src/plugin.json` の `version` を上げて、`main` に入れます。
2. 同じ番号のタグ（`v1.2.3`）を push します。zip が Release に載ります。
3. [GameCont-plugins](https://github.com/upnt/GameCont-plugins) に PR を出すと、アプリの一覧に載ります。

## ライセンス

[MIT License](LICENSE)
