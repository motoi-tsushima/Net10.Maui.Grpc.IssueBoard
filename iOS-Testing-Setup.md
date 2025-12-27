# iOS実機テスト セットアップガイド

## 概要
このドキュメントでは、iOS実機でこのアプリをテストするために必要な設定手順を説明します。

## 前提条件
- Windows PC（IPアドレス: 192.168.1.9）でAPIサーバーが起動していること
- iOS実機とWindows PCが同じネットワーク（Wi-Fi）に接続されていること
- Macにビルドホストとして接続されていること

## 1. API側の設定

### 1.1 launchSettings.json
`Api.Grpc.IssueBoard\Properties\launchSettings.json` で、デフォルトの `http` プロファイルを使用してください。
これにより、APIサーバーは `http://0.0.0.0:5008` でリッスンし、外部からのアクセスを受け付けます。

### 1.2 APIサーバーの起動
```bash
cd Api.Grpc.IssueBoard
dotnet run
```

### 1.3 ファイアウォールの設定（重要）
Windows Defenderファイアウォールでポート5008の受信接続を許可してください：

1. Windowsセキュリティ → ファイアウォールとネットワーク保護 → 詳細設定
2. 受信の規則 → 新しい規則
3. ポート → TCP → 特定のローカルポート: 5008
4. 接続を許可する
5. ドメイン、プライベート、パブリックすべてにチェック
6. 名前: "gRPC API Server" など

## 2. クライアント側（iOS）の設定

### 2.1 MauiProgram.cs
`Net10.Maui.Grpc.IssueBoard\MauiProgram.cs` で、iOS実機用のサーバーアドレスは既に設定済みです：
```csharp
#elif IOS
    serverAddress = "http://192.168.1.9:5008";
```

iOSシミュレータでテストする場合は、コメントを切り替えてください。

### 2.2 Info.plist（重要 - 手動編集が必要）
`Net10.Maui.Grpc.IssueBoard\Platforms\iOS\Info.plist` を以下のように編集してください：

```xml
<?xml version="1.0" encoding="UTF-8"?>
<!DOCTYPE plist PUBLIC "-//Apple//DTD PLIST 1.0//EN" "http://www.apple.com/DTDs/PropertyList-1.0.dtd">
<plist version="1.0">
<dict>
	<key>LSRequiresIPhoneOS</key>
	<true/>
	<key>UIDeviceFamily</key>
	<array>
		<integer>1</integer>
		<integer>2</integer>
	</array>
	<key>UIRequiredDeviceCapabilities</key>
	<array>
		<string>arm64</string>
	</array>
	<key>UISupportedInterfaceOrientations</key>
	<array>
		<string>UIInterfaceOrientationPortrait</string>
		<string>UIInterfaceOrientationLandscapeLeft</string>
		<string>UIInterfaceOrientationLandscapeRight</string>
	</array>
	<key>UISupportedInterfaceOrientations~ipad</key>
	<array>
		<string>UIInterfaceOrientationPortrait</string>
		<string>UIInterfaceOrientationPortraitUpsideDown</string>
		<string>UIInterfaceOrientationLandscapeLeft</string>
		<string>UIInterfaceOrientationLandscapeRight</string>
	</array>
	<key>XSAppIconAssets</key>
	<string>Assets.xcassets/appicon.appiconset</string>
	<key>NSAppTransportSecurity</key>
	<dict>
		<key>NSAllowsArbitraryLoads</key>
		<true/>
		<key>NSExceptionDomains</key>
		<dict>
			<key>192.168.1.9</key>
			<dict>
				<key>NSExceptionAllowsInsecureHTTPLoads</key>
				<true/>
				<key>NSIncludesSubdomains</key>
				<true/>
			</dict>
			<key>localhost</key>
			<dict>
				<key>NSExceptionAllowsInsecureHTTPLoads</key>
				<true/>
			</dict>
		</dict>
	</dict>
</dict>
</plist>
```

この設定により、iOSアプリからHTTP（非HTTPS）接続が許可されます。

## 3. 接続テスト手順

### 3.1 ネットワーク接続の確認
iOS実機から、Windows PCへのping疎通を確認してください（ネットワーク診断アプリを使用）。

### 3.2 APIサーバーの疎通確認
ブラウザやcurlで以下のURLにアクセスして、APIサーバーが応答することを確認：
```
http://192.168.1.9:5008/
```

正常に動作している場合、以下のようなメッセージが表示されます：
```
Communication with gRPC endpoints must be made through a gRPC client...
```

### 3.3 アプリのビルドとデプロイ
1. Visual StudioでiOS実機をターゲットに選択
2. デバッグ実行またはリリースビルド
3. アプリが起動したら、課題一覧の読み込みを試行

## 4. エラーハンドリング

アプリは以下の通信エラーを画面に表示します：

- **接続タイムアウト**: 30秒以内にサーバーから応答がない場合
- **サーバー接続不可**: サーバーが起動していない、またはネットワーク接続に問題がある場合
- **その他のgRPCエラー**: 詳細なエラーメッセージが表示されます

## 5. トラブルシューティング

### エラー: "サーバーに接続できません"
- Windows PCのIPアドレスが正しいか確認
- APIサーバーが起動しているか確認
- ファイアウォールでポート5008が開いているか確認
- iOS実機とWindows PCが同じネットワークに接続されているか確認

### エラー: "タイムアウト"
- ネットワークの速度が遅い可能性があります
- APIサーバーの負荷が高い可能性があります
- データベース接続の問題がある可能性があります

### Info.plistの変更が反映されない
- クリーンビルドを実行してください
- ビルド成果物を削除してから再ビルドしてください

## 6. Android実機テスト

Android実機でテストする場合は、`MauiProgram.cs` の以下のコメントを解除してください：

```csharp
#elif ANDROID
    // serverAddress = "http://10.0.2.2:5008";  // エミュレータ用
    serverAddress = "http://192.168.1.9:5008";  // 実機用
```

AndroidManifest.xmlは既に `usesCleartextTraffic="true"` が設定されているため、追加の設定は不要です。

## 7. セキュリティに関する注意事項

**重要**: この設定は開発・テスト環境専用です。本番環境では以下を実施してください：

- HTTPS（TLS/SSL）を使用する
- `NSAllowsArbitraryLoads` を `false` に設定する
- 特定のドメインのみを `NSExceptionDomains` に設定する
- 証明書の検証を有効にする
