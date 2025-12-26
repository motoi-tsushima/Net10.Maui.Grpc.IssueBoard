# 課題掲示板システム (.NET MAUI + gRPC)

このプロジェクトは、.NET MAUIクライアントとASP.NET Core gRPC APIサーバーで構成される課題管理掲示板システムです。

## プロジェクト構成

### 1. Api.Grpc.IssueBoard
ASP.NET Core gRPC APIサーバー

- データベース: SQL Server
- 通信プロトコル: gRPC (HTTP/2)
- ポート: 
  - HTTP: `http://localhost:5008`
  - HTTPS: `https://localhost:7030`

### 2. GrpcClient.IssueBoard
gRPC通信クライアントライブラリ

- Windows, Android, iOS対応
- HTTP/HTTP2接続サポート

### 3. Net10.Maui.Grpc.IssueBoard
.NET MAUIクライアントアプリケーション

- 対応プラットフォーム: Windows, Android, iOS, macOS
- アーキテクチャ: MVVM パターン

## セットアップ手順

### 1. データベースのセットアップ

SQL Serverに以下のテーブルを作成してください：

```sql
CREATE TABLE Issues (
    Id INT PRIMARY KEY IDENTITY(1,1),
    AuthorName NVARCHAR(50) NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    Category NVARCHAR(30) NULL,
    Title NVARCHAR(100) NOT NULL,
    Description NVARCHAR(2000) NOT NULL,
    Status INT NOT NULL DEFAULT 0,
    Resolution NVARCHAR(2000) NULL,
    ResolverName NVARCHAR(50) NULL,
    ResolvedAt DATETIME NULL
);
```

### 2. 接続文字列の設定

`Api.Grpc.IssueBoard\appsettings.json` を編集：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=YOUR_SERVER;Database=Samples;Integrated Security=True;..."
  }
}
```

### 3. APIサーバーの起動

```bash
cd Api.Grpc.IssueBoard
dotnet run
```

または Visual Studio で `Api.Grpc.IssueBoard` プロジェクトを起動プロジェクトに設定して実行。

**起動確認:**
- コンソールに "Now listening on: http://localhost:5008" が表示されることを確認

### 4. MAUIアプリの起動

Visual Studio で：
1. `Net10.Maui.Grpc.IssueBoard` をスタートアッププロジェクトに設定
2. ターゲットプラットフォーム (Windows/Android/iOS) を選択
3. F5 で実行

## 機能一覧

### 画面構成

| 画面名 | 説明 |
|--------|------|
| 課題一覧 (LIST) | 登録されている課題を一覧表示 |
| 課題新規登録 (CREATE) | 新しい課題を登録 |
| 課題内容表示 (DETAIL) | 課題の詳細情報を表示 |
| 課題内容編集 (EDIT) | 課題の内容を編集 |
| 課題削除確認 (DELETE) | 課題削除の確認と実行 |

### ステータス

| 値 | 表示名 |
|----|--------|
| 0 | 未着手 |
| 1 | 着手中 |
| 2 | 解決失敗 |
| 3 | 課題確認不能 |
| 4 | 解決済み |

## バリデーション

| 項目 | ルール |
|------|--------|
| 記入者氏名 | 必須、50文字以内 |
| カテゴリ名 | 30文字以内（省略可） |
| 課題タイトル | 必須、100文字以内 |
| 課題の文面 | 必須、2000文字以内 |
| 解決の文面 | 2000文字以内（省略可） |
| 解決担当者名 | 50文字以内（省略可） |

## トラブルシューティング

### 通信エラーが発生する場合

1. **APIサーバーが起動しているか確認**
   ```bash
   # 別のターミナルで
   netstat -ano | findstr :5008
   ```

2. **接続先アドレスの確認**
   - Windows: `http://localhost:5008` (MauiProgram.cs)
   - Android/iOS: サーバーのIPアドレスに変更が必要

3. **ファイアウォール設定**
   - ポート 5008 が開いているか確認

### 文字化けが発生する場合

XAMLファイルのエンコーディングをUTF-8 BOM付きに変換：

```powershell
Get-ChildItem "Net10.Maui.Grpc.IssueBoard\*.xaml" -Recurse -File | ForEach-Object { 
    $content = Get-Content $_.FullName -Raw -Encoding UTF8
    [System.IO.File]::WriteAllText($_.FullName, $content, (New-Object System.Text.UTF8Encoding $true))
}
```

### Android/iOSで接続する場合

`MauiProgram.cs` の接続先を変更：

```csharp
// localhostをサーバーのIPアドレスに変更
string serverAddress = "http://192.168.1.100:5008";  // 例
```

また、AndroidではHTTPクリアテキスト通信を許可する必要があります：

`Platforms/Android/AndroidManifest.xml`:
```xml
<application android:usesCleartextTraffic="true">
```

## 開発情報

- .NET バージョン: 10
- MAUI バージョン: 10.0.1
- gRPC パッケージ: Grpc.AspNetCore 2.64.0, Grpc.Net.Client 2.76.0

## ライセンス

学習用サンプルアプリケーション
