# API ドキュメント

このディレクトリには、BinaryToBase64Api の詳細な仕様、運用手順、設計資料を配置します。

## エンドポイント

- メソッド: `POST`
- パス: `/api/binary-to-base64`
- 認証レベル: `Function`
- リクエスト本文: バイナリデータ（raw body）
- レスポンス本文:

```json
{
  "base64": "<Base64文字列>"
}
```
