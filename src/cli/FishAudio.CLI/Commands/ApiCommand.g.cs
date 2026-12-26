#nullable enable

using System.CommandLine;

namespace FishAudio.CLI.Commands;

internal static partial class ApiCommand
{
    static partial void CustomizeCommand(ref Command command);

    public static Command Create()
    {
        var command = new Command("api", "Generated endpoint commands.");

                         command.Subcommands.Add(AgentBackgroundSoundsApiGroupCommand.Create());
                         command.Subcommands.Add(AgentDisclosureClipsApiGroupCommand.Create());
                         command.Subcommands.Add(AgentLLMModelsApiGroupCommand.Create());
                         command.Subcommands.Add(AgentSessionsApiGroupCommand.Create());
                         command.Subcommands.Add(AgentTestsApiGroupCommand.Create());
                         command.Subcommands.Add(AgentToolsApiGroupCommand.Create());
                         command.Subcommands.Add(AgentsApiGroupCommand.Create());
                         command.Subcommands.Add(AuditLogsApiGroupCommand.Create());
                         command.Subcommands.Add(AuthApiGroupCommand.Create());
                         command.Subcommands.Add(BillingApiGroupCommand.Create());
                         command.Subcommands.Add(CampaignsApiGroupCommand.Create());
                         command.Subcommands.Add(DoNotCallApiGroupCommand.Create());
                         command.Subcommands.Add(IntegrationsApiGroupCommand.Create());
                         command.Subcommands.Add(KnowledgeFoldersApiGroupCommand.Create());
                         command.Subcommands.Add(KnowledgeSourcesApiGroupCommand.Create());
                         command.Subcommands.Add(ModelApiGroupCommand.Create());
                         command.Subcommands.Add(OpenAPIApiGroupCommand.Create());
                         command.Subcommands.Add(OpenAPIV1ApiGroupCommand.Create());
                         command.Subcommands.Add(PhoneCallsApiGroupCommand.Create());
                         command.Subcommands.Add(PhoneNumbersApiGroupCommand.Create());
                         command.Subcommands.Add(PronunciationDictionariesApiGroupCommand.Create());
                         command.Subcommands.Add(TemplatesApiGroupCommand.Create());
                         command.Subcommands.Add(WalletApiGroupCommand.Create());
        CustomizeCommand(ref command);
        return command;
    }
}