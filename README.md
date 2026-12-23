# BinaryToBase64Api

Azure Functions v4 の .NET isolated worker で動作する .NET 10 API です。

## エンドポイント

- `POST /api/binary-to-base64`
- リクエスト本文: 変換するバイナリデータ（raw body）
- レスポンス本文: `{"base64":"<Base64文字列>"}`（`application/json`）
- 認証: Function キー

## ローカル実行

```powershell
cd src/BinaryToBase64Api
dotnet restore
dotnet build
func start
```

ローカル実行には Azure Functions Core Tools v4 と、`local.settings.json` の設定に応じて Azurite が必要です。ローカルのエンドポイント例:

```powershell
curl.exe -X POST "http://localhost:7071/api/binary-to-base64" --data-binary "@input.bin"
```

Azure Functions isolated worker は .NET Framework 4.8 を実行ターゲットにできないため、この API は .NET 10 のみをターゲットにしています。
