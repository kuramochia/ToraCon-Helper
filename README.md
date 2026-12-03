# ToraCon-Helper [![Current Release](https://img.shields.io/github/release/kuramochia/ToraCon-Helper)](https://github.com/kuramochia/ToraCon-Helper/releases) [![Licensed under the MIT License](https://img.shields.io/badge/license-MIT-blue.svg)](https://github.com/kuramochia/ToraCon-Helper/blob/master/LICENSE)

## なにこれ？
[HORI Force Feedback Truck Control System for Windows® PC（通称「トラコン」）](https://hori.jp/products/hpc/hpc-044/) を ETS2/ATS でちょっと便利にするためのヘルパーアプリです。

トラコン専用ってわけではないので、ほかのコントローラーやキーマウでも利用できます。

## 何するアプリ？
ETS2/ATS の [Telemetry SDK](https://modding.scssoft.com/wiki/Documentation/Engine/SDK/Telemetry) の仕組みを利用して、プラグインをインストールする以外の設定変更無しで、ちょっと便利な操作を自動化します。

今までの便利操作系ツールは Key2Key などを利用して実現はできましたが、ETS/ATS のキーコンフィグを変更する必要がありました。そしてプログラミングがわからないとちょっとハードルが高い。。

このアプリは、[Telemetry SDK](https://modding.scssoft.com/wiki/Documentation/Engine/SDK/Telemetry) の出力（外部アプリからテレメトリー情報を読み取る）と入力（外部アプリからコントローラーと同様に入力を送信）機能を両方を使って、ETS2/ATS のキーコンフィグ設定をほとんど変更せず、ちょっと便利な操作の自動化を実現しています。


## 動作要件
* Microsoft Windows 10 version 2004 (build 19041) 以降 / Windows 11、x64
    * アプリの技術的な最低要件です。OS 自体のサポート期間とは異なります。
* Windows App SDK 2.7 ランタイム
    * MSIX のフレームワーク依存関係として配布します。
* .NET 10 ランタイムはアプリに同梱します。.NET Framework 4.8 は不要です。
* ETS2 / ATS
    * Telemetry DLL が x64 版のみ提供しているので、x86 でゲームされている方は利用できません。

## セットアップ方法
このブランチは Windows App SDK / WinUI 3 への移行版です。Microsoft Store の公開版とは異なる場合があります。開発版の起動方法は[開発・ビルド](#開発ビルド)を参照してください。

1. 下記のリンクをクリックし、Microsoft Store から ToraCon-Helper をダウンロード、インストールしてください。

<a href="https://apps.microsoft.com/detail/9n2vdmrmjw1s?referrer=appbadge&mode=direct">
	<img src="https://get.microsoft.com/images/en-us%20dark.svg" width="400"/>
</a>

2. `ToraCon-Helper` を起動します。
3. 初回起動時やアプリ更新時は、Telemetry DLL のインストールや更新が必要になるため、次のようなメッセージが表示されます。
  * 「はい」を選択すると、（Steam の既定のゲーム インストール先が Program Files なので）管理者権限でインストール プロセスが起動します。
  * 最新版の Telemetry DLL に更新後、次回以降の起動時はこちらは表示されません。

![](images/TelemetryDllInstallDialog.png)

上の確認ダイアログ画像は旧 WPF 版の参考画像です。WinUI 3 版は標準の ContentDialog で同じ確認を行います。UAC をキャンセルしても、本体は引き続き利用できます。

4. Telemetry DLL のインストールプロセスは、次のようなウィンドウが表示されます。エラーが無ければ、DLL のコピーは終了です。右下の「閉じる」ボタンで閉じてください。
  * もし、__「エラーが発生しました」__ と表示された場合は、表示内容と一緒に [Issues](https://github.com/kuramochia/ToraCon-Helper/issues) へお願いします。
  * Telemetry DLL を手動でインストールする場合は、「プラグインを手動でコピー」ボタンを押し、表示された `ToraCon-scs-telemetry.dll` を ETS2/ATS のインストールフォルダ (例: Euro Truck Simulator 2\bin\win_x64\plugins) にコピーしてください。
  
![](images/TelemetryDllInstallWindow.png)

上の導入画面は WinUI 3 版です。ゲーム未導入の環境で取得したため、DLL のコピー結果は含みません。

5. アプリ本体は次のような画面が表示されます。

![](images/appimage.png)

## アプリの設定
設定を変更すると、`MyDocuments¥ToraCon-Helper` フォルダに `ToraCon-Helper_Settings.json` を出力します。

旧版の JSON 設定（v1 / v2）、ゲームデータフォルダ、最後に表示したページを引き継ぎます。v1 の旧プロパティ名を変換するときは、元ファイルを `.bak` に退避します。破損した設定を初期値で上書きせず、エラーを表示します。

ウィンドウ位置・サイズは `ToraCon-Helper_Window.json` に保存します。最小サイズは 480 × 320 DIPs です。初回のみ、同じアプリの旧 `user.config` を LocalAppData および MSIX の LocalCache 内から読み込みます。旧ファイルは削除せず、新形式が既にある場合はそちらを優先します。DPI を考慮し、保存先のモニターがなくなった場合は利用可能な作業領域へ補正します。

### 全体設定
#### テレメトリー動作
* [Telemetry SDK](https://modding.scssoft.com/wiki/Documentation/Engine/SDK/Telemetry) を利用して、ETS2/ATS からテレメトリー情報を取得します。これを On にしないと、下記の各アクションが動作しません。

#### アプリ終了時にタスクトレイに格納
* このアプリケーションを「×」で終了したときに、アプリを終了せず、タスクトレイに収納します。

#### 起動時にタスクトレイに格納
* このアプリケーションを再度起動したときに、画面を表示させずにタスクトレイに常駐します。
* 画面を表示したいときはタスクトレイのアイコンをダブルクリック、または右クリック → 表示 を選択します。

#### 起動時に最小化
* このアプリケーションを再度起動したときに、画面を最小化した状態にします。
* [起動時にタスクトレイに格納](#起動時にタスクトレイに格納) をオンにしている場合は、そちらを優先します。

#### スタートアップに登録
* Windows ユーザーのログイン時に自動的にこのアプリを起動するように設定できます。
  * 既定で On になっていますので、必要に応じて変更してください。
* 「設定」 ボタンを押すと、Windows のスタートアップ設定画面が表示されます。


### ウィンカー関連 アクション設定
#### ウィンカー戻す動作を実車に近づける
* ウィンカーが出ているときに、逆側のウィンカー入力をすると、ウィンカーを消すことができます。（ただし一瞬だけ逆側のウィンカーが表示されます）

#### (トラコン専用) DirectInput を使ってウィンカー戻す動作を実車に近づける
* ウィンカーが出ているときに、逆側のウィンカー入力をすると、ウィンカーを消すことができます。
  * 制限事項を撤廃するために DirectInput API を使って、トラコンのウィンカー入力を行います。
  * [HORI Force Feedback Truck Control System for Windows® PC（通称「トラコン」）](https://hori.jp/products/hpc/hpc-044/) 専用です。
  * ETS2/ATS のキー設定から、左右のウィンカーの割り当てを「解除」してください。
  * ウィンカーレバーは、`左レバー(Button40,41)` または `右レバー(Button46,47)` を選択できます。
  * 上記の DirectInput を利用しないアクションとは併用できませんので、どちらかを有効にしてお使いください。

#### ウィンカー オートキャンセルのハンドル回転角度変更

* ウィンカー オートキャンセルが動作するハンドル回転角度を指定できます。
* まず、ゲームで設定しているハンドルの回転角度を指定します。
* そのあと、オートキャンセルが動作するまでのハンドル角度を指定します。

#### 高速道路 車線変更用ショート ウィンカー
* 高速道路等で、車線変更用にウィンカーを出したら数秒で自動的に消える機能です。
* 一部の実車では、レバーを軽く押す、という操作なのですが、実現できないため、下記３つの条件指定で動作します。
  * 有効になる最低速度
  * 無効になるハンドル回転角度
  * ウィンカーが消えるまでの時間
* まずは初期値でお試しいただき、必要に応じて各条件を変更ください。

#### リバースギアとフラッシャー(ハザードランプ)を連動する
* リバースギアに入れた時に自動的にフラッシャー(ハザードランプ)を点灯させ、リバース解除時に消灯します。
  * リバースギアに入れる前にフラッシャー(ハザードランプ)が点灯している場合はこの設定を無視します。
    * リバース解除時のみフラッシャー(ハザードランプ)を消灯しないオプションもあります。

### リターダー関連 アクション設定
#### 指定速度以下でリターダーを全部戻す

* 指定された速度以下でリターダーを戻す入力を行うと、リターダーを一気に全段戻します。
* その下のスライダーで、リターダーを全部戻す速度を指定します。0~100 km/h が指定できます。

#### リターダー1段入れたら全段入れる

* リターダーが0段の状態から1段入れると、一気にトラックの持つ最大段数まで上げます。

#### リターダーフルから1段戻したら全段戻す

* リターダーを最大段数から一段下げると、一気に全段戻します。

#### 指定速度以下でリターダーを自動的にオフ
* 指定された速度以下になると、リターダーを操作無しに自動的にオフにします。
* 信号で停止したとき、リターダーをオフにし忘れてしまうことがなくなります。
* また、リターダーを普段利用しない場合でも、不意にリターダーをオンにしてしまった場合に、自動的にオフに戻ります。

#### リターダーの入力を N 段スキップ
* リターダーは通常4段や5段の操作が可能ですが、素早く操作したい方向けに、N 段スキップして、疑似的に操作段数を減らします。
* 1 段スキップの場合、リターダーの操作をする度に、0 -> 2 -> 4 段になります。戻す場合も同様です。

#### アクセルを踏んでいる状態でリターダーを戻す入力を行うと、リターダーを一気に全段戻す
* アクセルを踏んでいる状態(10%以上)でリターダーを戻す入力を行うと、リターダーを一気に全段戻します。
  * 加速してクルコン入れようとしたらリターダーがオンのままで怒られたとき、料金ゲート通過後の加速時にリターダーをオフにしたいときに便利です。

### エンジンブレーキ関連 アクション設定
#### 指定速度以下でエンジンブレーキを自動的にオフ

* 指定された速度以下になると、エンジンブレーキ トグルスイッチを押して自動的にオフにします。
* 「エンジンブレーキのトグル」キーを利用している場合に便利です。
* 信号で停止したとき、エンジンブレーキをオフにし忘れてしまうことがなくなります。
* また、エンジンブレーキを普段利用しない場合でも、不意にエンジンブレーキをオンにしてしまった場合に、自動的にオフに戻ります。

### その他 アクション設定
#### 制限速度に合わせてクルーズコントロールを自動設定
* 走行中の道路の制限速度に、クルーズコントロールの設定速度を自動調節します
  * CC 設定後、CC速度の上下を一度でも行うと、そのCC速度をキープします（制限速度に追従しなくなります）
  * CC を一度オフにするとリセットされ、再度 CC をオンにすると制限速度に合わせて追従します。
* ATS で MPH 表記の場合は、`ATS で MPH を使う` をオンにしてください
* クルーズコントロールの増減をした時のステップをゲーム内で 1,3,5 から選べますが、アプリから取得できないため、同じ値を選択してください。

#### 給油を開始すると、ボタンを離しても満タンまで給油し続ける

* 給油時に Enter や OK ボタンを一度押して、給油を開始してしまえば、ボタンを離しても満タンまで給油が続きます（代わりにボタンを押し続けます）
* 給油するとき、満タンになるまでボタンを押し続けるのが面倒な方向けです。

## PowerToys
ETS2/ATS のいろんなフォルダ・ファイルを簡単に閲覧・起動できるページを用意しました。

![](images/appPowerToyPageImage.png)

画像のデータフォルダは表示例です。

次のゲーム内情報とバス情報の画像は、表示確認用の模擬テレメトリーで取得した WinUI 3 版の画面です。

![ゲーム内情報](images/game_info.png)

### PowerToys ページでできること
* ゲームの起動
* ゲームフォルダ の表示
* データフォルダ の表示と変更
  * ETS2/ATS の起動引数で `-homedir "D:\ETS2"` 等の設定をしている場合は、環境に合わせて修正してください。
* game.log.txt の（関連付けられたアプリでの）表示
* config.cfg の（関連付けられたアプリでの）表示
* mod フォルダ の表示
* プロファイルの一覧
  * ローカル プロファイルと Steam プロファイルが対象
  * 謎の(!?)プロファイル名をデコードして表示
  * 最終更新時刻が新しい順に表示
  * クリックするとそのプロファイルを開きます
* Info
  * 車両
  * 移動距離、所要時間
  * 荷物名
  * 休息までの時間、法定休憩までの時間
  * ゲーム内時間
  * リアル時間

### バスの情報表示
PowerToys ページの Info は、バスジョブの情報表示にも対応しました。

* 車両名
* 停留所の進捗（現在 / 全体）
* 移動距離
* 満足度
* 各区間の出発・到着停留所、予定到着時刻までの残り時間、到着予定時刻
* ゲーム内時間

![バスジョブの情報表示](images/bus_info.png)

## 開発・ビルド

* Visual Studio 2026、WinUI / MSIX および C++ デスクトップ開発ツール（MSVC v145）
* Windows SDK 10.0.26100.0
* .NET 10 をターゲットにできる .NET SDK（この移行では SDK 11.0.100 でもビルド・実行を確認）

UI は標準 WinUI 3 と次のライブラリを使います。WPF-UI / Windows Forms は使用しません。

| ライブラリ | バージョン | 用途 |
| --- | --- | --- |
| Microsoft.WindowsAppSDK | 2.7.0 | WinUI 3、AppWindow、ContentDialog |
| CommunityToolkit.WinUI.Controls.SettingsControls | 8.2.251219 | SettingsCard / SettingsExpander |
| H.NotifyIcon.WinUI | 2.4.1 | トレイアイコン、表示 / PowerToys / 終了メニュー |

WPF の Card.Footer、MultiBinding、トリガー、IsChecked はそのまま利用できないため、カード内の縦配置、表示用プロパティ・コンバーター、IsOn と明示的な TwoWay バインディングへ移植しています。H.NotifyIcon のネイティブメニュー変換では MenuFlyoutItem の Click ハンドラーが転送されないため、各項目を ICommand で接続しています。トレイの自動効率モードは無効にし、非表示中もテレメトリーを処理します。上記の組合せは、依存バージョンの下限確認だけでなく、実際の MSIX 起動・入力操作でも確認しています。

参考: [Microsoft の WPF 移行ガイド](https://learn.microsoft.com/windows/apps/windows-app-sdk/migrate-to-windows-app-sdk/wpf-patterns-winui3)、[SettingsCard](https://learn.microsoft.com/dotnet/communitytoolkit/windows/settingscontrols/settingscard)、[SettingsExpander](https://learn.microsoft.com/dotnet/communitytoolkit/windows/settingscontrols/settingsexpander)、[H.NotifyIcon](https://github.com/HavenDV/H.NotifyIcon)。

### Visual Studio からデバッグ実行

ソリューション構成を `Debug | x64` にし、`ToraConHelper` をスタートアップ プロジェクトに設定して F5 を押します。本体は MSIX に配置せずに起動するため、x64 の Windows App Runtime 2.7 が必要ですが、署名証明書や開発者モードは不要です。MSIX の動作確認は、以下の Release ビルドと開発用登録を使用してください。

### MSIX のビルドと実行

Developer PowerShell for VS から実行します。ソリューションの Release ビルドで、同梱する x64 ネイティブプラグインも生成します。

```powershell
msbuild .\ToraCon-Helper.sln /restore /p:Configuration=Release /p:Platform=x64 /p:AppxPackageSigningEnabled=false /p:GenerateAppxPackageOnBuild=true /p:AppxBundle=Never
dotnet test .\tests\ToraConHelper.Tests\ToraConHelper.Tests.csproj --configuration Release
```

WAP の復元では、UAP をターゲットとする包装プロジェクトに対して NU1701 / NU1702 の互換性警告が出る場合があります。本体は `net10.0-windows10.0.26100.0` のフルトラストアプリであり、UWP への移植ではありません。C# SDK は引き続き `netstandard2.0` ですが、WAP が参照先にも `win-x64` を指定して発行するため、その復元ターゲットも用意しています。

開発者モードが有効で、Windows App SDK / VCLibs の依存パッケージが導入済みの場合、署名せずに Release のレイアウトを開発用登録できます。

```powershell
Add-AppxPackage -Register (Resolve-Path .\ToraConHelperWap\bin\x64\Release\AppxManifest.xml)
& "$env:LOCALAPPDATA\Microsoft\WindowsApps\ToraConHelper_installer.exe"
```

エイリアス名に `installer` を含みますが、引数なしは通常起動です。`-install` は DLL 導入を実行するため、画面確認だけを目的に付けないでください。通常は本体の確認ダイアログから、UAC 承認後に別プロセスを起動します。

上のビルドコマンドが作る MSIX は未署名です。一般配布には適切な署名または Store での処理が必要です。既存の Store Identity / Application Id / スタートアップ TaskId / 実行エイリアスは維持しています。Debug の登録で VCLibs Debug の依存不足になる場合は、対応する Visual Studio の開発コンポーネントを導入するか、Release 構成で確認してください。

### 移行時の検証状況

* 設定 v1 / v2、全設定のラウンドトリップ、破損・保存失敗時の元データ保護、旧ウィンドウ座標の読込、表示単位・警告境界の自動テスト 25 件に合格。
* x64 Debug 本体、Release ソリューションおよび MSIX のビルドを確認。
* 実際の MSIX で全ページ、幅 480・高さ 320 DIPs の最小サイズ、狭い幅での折り返し、トグル / Slider / enum・数値 ComboBox / データフォルダの保存、プロファイル表示を確認。Home 32 個・PowerToys 2 個の入力バインディングは旧版と照合。
* トレイ起動優先、最小化起動、閉じて格納、二重起動時の復帰、終了要求、導入モードと本体の独立起動を確認。
* H.NotifyIcon の通知ウィンドウへのダブルクリック通知と、実際のネイティブメニューの「表示」「PowerToys を表示」「終了」を確認。
* 模擬共有メモリー入力で ATS の mile 表示、24 時間を超える時間、休息警告、バスの表示切替・停留所・超過表示、トレイ格納中の更新を確認。実ゲームや実機での合格を意味しません。

配布前の追加確認: HORI 実機と ETS2 / ATS での各入力、実ゲームへの昇格 DLL コピーと UAC 拒否、Windows 10、複数モニター / 150%・200% DPI、ライト / ハイコントラスト、署名済み旧版からの MSIX 上書き更新とスタートアップ状態の保持、.NET ランタイム未導入のクリーン環境。今回の端末ではこれらを一括検証していません。

## バグを発見した
[Issues](https://github.com/kuramochia/ToraCon-Helper/issues) をお願いします。

## 機能追加してほしい
[Discussions](https://github.com/kuramochia/ToraCon-Helper/discussions) や、[X(旧 Twitter)](https://x.com/kuramochia) にご相談ください。ただしやるとは言ってない。
 
## 参考にした Repository
先人の知恵、素晴らしい。感謝。~~ほぼパクり~~参考にさせていただきました。
* https://github.com/RenCloud/scs-sdk-plugin
* https://github.com/ETS2LA/scs-sdk-controller

## このアプリ作成の過程で手伝っていただいた方々
Key2Key のスクリプト作成含め、X でこのお三方にはいろいろご相談させていただきました。誠にありがとうございました！
* [ネック さん](https://x.com/NekMtNk)
    * ことの発端となった[ウインカー動作変更を Key2Key で実装](https://wiki3.jp/controller-mod/page/6)された方。
* [hideG さん](https://x.com/hideG_ran)
    * ETS2Talk などの ETS2 向けアプリ作成先駆者。
* [ダーさん](https://x.com/Darling04476831)
    * まなスカ、SCANIA 2016 S/R バニラ車両用 新型テールランプ with シーケンシャルウインカー 等の Modder。

## Telemetry 情報の一覧
[RenCloud](https://github.com/RenCloud/) さんの [README](https://github.com/RenCloud/scs-sdk-plugin/blob/master/README.md#telemetry-fields-and-the-c-object) を確認してください。

### （参考）バスジョブのテレメトリー
SDK 1.17 のバスジョブ情報は C# API の `SCSTelemetry.BusJobValues` で取得できます。`Stages` に全ステージの停留所、予定・実績時刻、予定乗降人数が入り、`CurrentStageIndex` は 0 始まりです。時刻はゲーム内の分で、未提供の値は `null` です。実行中の平均満足度は `AverageSatisfaction`、完了時の満足度は `GamePlay.JobDelivered.PassengerSatisfaction` で参照できます。

バスジョブも既存の `JobStarted`・`JobDelivered`・`JobCancelled` イベントの対象です。`SpecialEventsValues.ActiveJobType` は `Bus` になります。通常の `JobValues` の出発・到着都市の ID と名前には、それぞれ最初のステージの出発停留所と最後のステージの到着停留所が入ります。停留所の種類は `BusJobValues.Stages` で確認できます。

PowerToys のステージ表示では、現在時刻と予定到着時刻の差を「到着予定まで」として表示します。予定時刻前はマイナスで緑、予定時刻を過ぎるとプラスで赤く表示されます。これは予定時刻までの時間であり、予想到着時刻やゲーム内の遅延表示ではありません。

全ステージは既存の 32 KiB マップとは別の共有メモリで渡されます。読み取りに失敗した場合は `BusJobValues.Error` に理由が入り、ステージを一部だけ正常データとして返すことはありません。ステージ数の固定上限はありませんが、データサイズは 4 GiB 未満で、利用可能なメモリ等の OS 制限を受けます。`SCSSdkConvert.Convert` にメインマップだけを直接渡した場合、別マップにあるステージは取得できないため、`SharedMemory.Update` または `SCSSdkTelemetry` を使用してください。
