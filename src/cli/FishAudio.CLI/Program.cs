#nullable enable

using System.CommandLine;
using FishAudio.CLI;
using FishAudio.CLI.Commands;

var rootCommand = new RootCommand(@"CLI tool for the FishAudio SDK.");
rootCommand.Options.Add(CliOptions.ApiKey);
rootCommand.Options.Add(CliOptions.BaseUrl);
rootCommand.Options.Add(CliOptions.Json);
rootCommand.Options.Add(CliOptions.Output);
rootCommand.Options.Add(CliOptions.OutputDirectory);
rootCommand.Subcommands.Add(AuthCommand.Create());
rootCommand.Subcommands.Add(AgentBackgroundSoundsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AgentDisclosureClipsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AgentLLMModelsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AgentSessionsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AgentTestsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AgentToolsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AgentsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AuditLogsApiGroupCommand.Create());
rootCommand.Subcommands.Add(AuthApiGroupCommand.Create());
rootCommand.Subcommands.Add(BillingApiGroupCommand.Create());
rootCommand.Subcommands.Add(CampaignsApiGroupCommand.Create());
rootCommand.Subcommands.Add(DoNotCallApiGroupCommand.Create());
rootCommand.Subcommands.Add(IntegrationsApiGroupCommand.Create());
rootCommand.Subcommands.Add(KnowledgeFoldersApiGroupCommand.Create());
rootCommand.Subcommands.Add(KnowledgeSourcesApiGroupCommand.Create());
rootCommand.Subcommands.Add(ModelApiGroupCommand.Create());
rootCommand.Subcommands.Add(OpenAPIApiGroupCommand.Create());
rootCommand.Subcommands.Add(OpenAPIV1ApiGroupCommand.Create());
rootCommand.Subcommands.Add(PhoneCallsApiGroupCommand.Create());
rootCommand.Subcommands.Add(PhoneNumbersApiGroupCommand.Create());
rootCommand.Subcommands.Add(PronunciationDictionariesApiGroupCommand.Create());
rootCommand.Subcommands.Add(TemplatesApiGroupCommand.Create());
rootCommand.Subcommands.Add(WalletApiGroupCommand.Create());
rootCommand.Subcommands.Add(CliCompletion.CreateCommand(rootCommand, @"fish-audio"));

return await rootCommand.Parse(args).InvokeAsync().ConfigureAwait(false);