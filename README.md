# タスク管理アプリ（編集中）
## アプリ概要
タスク管理が行える簡単なアプリです。
機能としては以下が可能です。
- タスク一覧表示
- タスク詳細表示
- タスク新規作成
- タスク編集
- タスク削除

#### 対応中の問題
現在、ステータスをドロップダウン形式に変更中

## 起動方法（VisualStudio）
1. プロジェクトフォルダのルートディレクトリで`docker compose up -d`
2. データベースのマイグレーションのためパッケージマネージャーコンソールで`Update-Database`
3. `ctrl+F5`もしくはエディタ上部の`デバッグなしで開始`ボタンをクリック


## 実装時に工夫した点、悩んだ点
#### 工夫した点
- 環境差異を生まないためDockerによるDB構築
#### 悩んだ点
- VisualStudio全般とRazorPageに慣れるのに苦労
    - 特にコードジェネレーターが動かないエラーに悩まされた
- バリデーション
    - PostgreSQLのタイムゾーン情報が厳格だった
    - DB登録にはUTCにしなければいけない一方で日本時間とのズレがあるため9時間加算して処理
    - タスクを編集した際に作成日が0001/01/01になる挙動の解消方法に悩んだ


## もっと時間があれば改善したい点
#### コンテナの活用
- .NETのバージョンなども環境差異を生まないようにDockerで環境構築出来るようにする
#### 環境変数ファイルの作成
- DBの接続情報（ユーザー名やパスワード）を`appsettings.json`に直に書き込んでいるのでconfigやenvファイルなどから参照するように変更
- 将来的に外部APIを呼び出すときのシークレットなども記載できる


## 参考にした情報
#### 公式チュートリアル
- [チュートリアル: ASP.NET Core の Razor Pages の概要](https://learn.microsoft.com/ja-jp/aspnet/core/tutorials/razor-pages/razor-pages-start?view=aspnetcore-10.0&tabs=visual-studio)
- [パート 2: ASP.NET Core で Razor ページ アプリにモデルを追加する](https://learn.microsoft.com/ja-jp/aspnet/core/tutorials/razor-pages/model?view=aspnetcore-10.0&tabs=visual-studio)
#### DB関連
- [Dockerでpostgresqlを構築する](https://zenn.dev/ayano_sakai/articles/42e64d873bf7df)
- [ASP.NET Core MVC の DB接続の設定](https://qiita.com/te-k/items/0fb0adadf00e264f4c0b)
- [NpgsqlでTIMESTAMP WITH TIME ZONE列の更新](https://qiita.com/kkino90h/items/7afef2ebcea80208596c)
#### 他参考サイト
- [【VisualStudio】コードジェネレーターが働かなかった【備忘録】](https://qiita.com/ruemura3/items/20bb24c7dd8761d52be8)
- [はじめてのASP.Net Razor Pages(Webサイトの作り方編)](https://qiita.com/Pir0/items/da4f31bc57e41c305951)
- []()

