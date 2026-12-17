# Syncfusion Document SDK Blazor Samples

This repository contains Blazor demos for the [Syncfusion Document SDK for Blazor](https://www.syncfusion.com/document-processing). The Document SDK includes libraries for creating, manipulating, and converting PDF, Word, Excel, and PowerPoint documents.

The repository includes:

- Blazor Server demos
- Blazor WebAssembly (WASM) demos
- Shared samples and assets used by the demos

## Requirements

Install the .NET SDK that corresponds to the demo you want to run:

- [.NET 8](https://dotnet.microsoft.com/download/dotnet/8.0)
- [.NET 9](https://dotnet.microsoft.com/download/dotnet/9.0)
- [.NET 10](https://dotnet.microsoft.com/download/dotnet/10.0)
- [.NET 11](https://dotnet.microsoft.com/download/dotnet/11.0)

For general framework requirements, see the [Blazor system requirements](https://blazor.syncfusion.com/documentation/system-requirements/).

## Get the samples

Clone the repository, or [download a ZIP archive](https://github.com/syncfusion/document-sdk-blazor-demos/archive/refs/heads/master.zip).

```powershell
git clone https://github.com/syncfusion/document-sdk-blazor-demos.git
cd document-sdk-blazor-demos
```

## Build and run a demo

Open a terminal in the repository root. Restore packages, build the project, and run it using the commands for the selected .NET version and hosting model.

### Blazor Server

#### .NET 11

```powershell
dotnet restore ".\Blazor-Server-Demos\Blazor_Server_Demos_NET11.csproj"
dotnet build ".\Blazor-Server-Demos\Blazor_Server_Demos_NET11.csproj" --no-restore
dotnet run --project ".\Blazor-Server-Demos\Blazor_Server_Demos_NET11.csproj" --no-restore
```

#### .NET 10

```powershell
dotnet restore ".\Blazor-Server-Demos\Blazor_Server_Demos_NET10.csproj"
dotnet build ".\Blazor-Server-Demos\Blazor_Server_Demos_NET10.csproj" --no-restore
dotnet run --project ".\Blazor-Server-Demos\Blazor_Server_Demos_NET10.csproj" --no-restore
```

#### .NET 9

```powershell
dotnet restore ".\Blazor-Server-Demos\Blazor_Server_Demos_NET9.csproj"
dotnet build ".\Blazor-Server-Demos\Blazor_Server_Demos_NET9.csproj" --no-restore
dotnet run --project ".\Blazor-Server-Demos\Blazor_Server_Demos_NET9.csproj" --no-restore
```

#### .NET 8

```powershell
dotnet restore ".\Blazor-Server-Demos\Blazor_Server_Demos_NET8.csproj"
dotnet build ".\Blazor-Server-Demos\Blazor_Server_Demos_NET8.csproj" --no-restore
dotnet run --project ".\Blazor-Server-Demos\Blazor_Server_Demos_NET8.csproj" --no-restore
```

### Blazor WebAssembly

#### .NET 11

```powershell
dotnet restore ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET11.csproj"
dotnet build ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET11.csproj" --no-restore
dotnet run --project ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET11.csproj" --no-restore
```

#### .NET 10

```powershell
dotnet restore ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET10.csproj"
dotnet build ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET10.csproj" --no-restore
dotnet run --project ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET10.csproj" --no-restore
```

#### .NET 9

```powershell
dotnet restore ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET9.csproj"
dotnet build ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET9.csproj" --no-restore
dotnet run --project ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET9.csproj" --no-restore
```

#### .NET 8

```powershell
dotnet restore ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET8.csproj"
dotnet build ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET8.csproj" --no-restore
dotnet run --project ".\Blazor-WASM-Demos\Blazor_WASM_Demos\Blazor_WASM_Demos_NET8.csproj" --no-restore
```

After the application starts, open the URL printed by the .NET CLI, such as `http://localhost:5000` or `https://localhost:5001`.

## Run in Visual Studio

1. Open the matching solution file from `Blazor-Server-Demos` or `Blazor-WASM-Demos`.
2. Select the demo project as the startup project if required.
3. Press `Ctrl+F5` to run the demo without debugging.

## Documentation

- [Word (DocIO)](https://help.syncfusion.com/file-formats/docio/create-word-document-in-blazor)
- [PDF](https://help.syncfusion.com/file-formats/pdf/create-pdf-document-in-blazor)
- [PowerPoint (Presentation)](https://help.syncfusion.com/file-formats/presentation/create-read-edit-powerpoint-files-in-blazor)
- [Excel (XlsIO)](https://help.syncfusion.com/file-formats/xlsio/create-read-edit-excel-files-in-blazor-c-sharp)

## License

Syncfusion Blazor samples are available under the Syncfusion Essential Studio program and can be licensed under the Syncfusion Community License Program or a commercial license.

To qualify for the Syncfusion Community License Program, review the eligibility requirements and terms on the [Syncfusion license page](https://www.syncfusion.com/sales/communitylicense).

Customers who do not qualify for the community license can contact [sales@syncfusion.com](mailto:sales@syncfusion.com) for commercial licensing options.

You may not use this product without purchasing a Community License or a Commercial License and agreeing to the applicable license terms.

The Syncfusion license terms can be found at [https://www.syncfusion.com/content/downloads/syncfusion_license.pdf](https://www.syncfusion.com/content/downloads/syncfusion_license.pdf).

## Support and feedback

- For help, contact the [Syncfusion support team](https://support.syncfusion.com/) or post in the [community forums](https://www.syncfusion.com/forums?utm_source=github&utm_medium=listing&utm_campaign=blazor-samples).
- To renew a subscription or discuss sales, visit [Syncfusion sales](https://www.syncfusion.com/sales/products?utm_source=github&utm_medium=listing&utm_campaign=blazor-samples) or email [salessupport@syncfusion.com](mailto:salessupport@syncfusion.com).
- To request a feature, use the [Syncfusion feedback portal](https://www.syncfusion.com/feedback/blazor-components).
