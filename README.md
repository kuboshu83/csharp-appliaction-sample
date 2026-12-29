## アプリケーションの実行部分

System.CommandLineと汎用ホストを使用してアプリケーションを組み立てる場合は、
コマンドライン引数をSystem.CommandLineで処理して、その結果を汎汎ホストで取り扱います。

```csharp
new RootCommand("アプリケーションの説明").SetAction(parseResult => {
    // 汎用ホストを使用したアプリケーションの実行
    // --vesion, --helpを使用した場合は実行されません。
});
rootCommand.Parse(args).Invoke();
```

このように記述すると、バージョンやヘルプオプションを指定した際には、アプリケーションは汎用ホストを使用したコードは実行しないで、バージョン情報などを表示して終了します。

## コマンドライン引数の取り扱い

コマンドライン引数の取り扱いには[System.CommandLine](https://learn.microsoft.com/ja-jp/dotnet/standard/commandline/)を使用します。

[汎用ホスト](https://learn.microsoft.com/ja-jp/dotnet/core/extensions/generic-host?tabs=appbuilder)を使用使用している場合は、コマンドライン引数が汎用ホストに渡されないよう、
汎用ホストのビルダーのファクトリー関数を引数無しで呼び出してください。

```csharp
var builder = Host.CreateApplicationBuilder();
```

### コマンドライン引数を汎用ホストで使用する場合

ファクトリー関数に引数を渡さないため、直接コマンドライン引数を汎用ホストに渡すことはできません。
そこで、コマンドライン引数を汎用ホストに渡したい場合は、System.CommandLineで処理した引数を[Memory configuration provider](https://learn.microsoft.com/ja-jp/dotnet/core/extensions/configuration-providers#memory-configuration-provider)経由で汎用ホストに渡します。

```csharp
public static void RunApplication()
{
    var rootCommand = new RootCommand("アプリケーションの説明");

    // コマンドラインオプションの作成と追加 
    var dbOption = new Option<string>("--db")
    {
        Descripton = "データベースのホスト名",
        Required = false,
    };
    rootCommand.Options.Add(dbOption);

    // コマンドライン引数の解析とアプリケーションの実行
    rootCommand.SetAction(parseResult => {
        //  System.CommandLineからコマンドライン引数を抽出する
        var dbHost = parseResult.GetValue(dbOption);
        CreateAndRunGenericHost(dbHost);
    });
    rootCommand.Parse(args).Invoke();
}

// 汎用ホストの生成と実行をする関数
public static void CreateAndRunGenericHost(string? dbHost)
{
    // コマンドライン引数を Memory configuration providerに渡すために辞書に登録する
    var commandLineOptions = new Dictionary<string, string?>();
    if (dbHost != null)
    {
        commandLineOptions["database:host"] = dbHost;
    }

    var builder = Host.CreateApplicationBuilder();
    // コマンドライン引数をMemory configuration provider経由で汎用ホストに登録
    builder.Configuration.AddInMemoryCollection(commandLineOptions);

    // サービスやログの設定
    ...

    // 汎用ホストを生成
    var host = builder.Build();

    // サービスを取得して実行
    ...
}

```
