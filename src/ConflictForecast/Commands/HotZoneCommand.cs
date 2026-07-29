using ConflictForecast.Feedback;
using ConflictForecast.Services;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Dialog.Commando.SptCommands;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Dialog;
using SPTarkov.Server.Core.Models.Eft.Profile;
using SPTarkov.Server.Core.Services;

namespace ConflictForecast.Commands;

[Injectable]
public sealed class HotZoneCommand(
    MailSendService mailSendService,
    ForecastState state,
    FeedbackReportService feedbackReportService
) : ISptCommand
{
    public string Command => "hotzone";

    public string CommandHelp =>
        "spt hotzone\n"
        + "  Show the current Conflict Forecast status.\n\n"
        + "spt hotzone report\n"
        + "  Create a sanitized local feedback report.";

    public ValueTask<string> PerformAction(
        UserDialogInfo commandHandler,
        MongoId sessionId,
        SendMessageRequest request
    )
    {
        var message = HotZoneCommandParser.Parse(request.Text) switch
        {
            HotZoneCommandAction.Status => ForecastMessageFormatter.Format(state.Snapshot()),
            HotZoneCommandAction.Report => FormatReportResult(feedbackReportService.CreateReport()),
            _ => "Invalid Conflict Forecast command. Use 'spt help' for command information.",
        };

        mailSendService.SendUserMessageToPlayer(
            sessionId,
            commandHandler,
            message
        );

        return ValueTask.FromResult(request.DialogId);
    }

    private static string FormatReportResult(FeedbackReportWriteResult result)
    {
        return result.Success
            ? $"Conflict Forecast report {result.ShortReportId} was saved in this mod's reports folder as "
                + $"{result.FileName}. Review it before attaching it to an issue."
            : "Conflict Forecast could not create a report. No report was saved. "
                + "Check the server log for error code CF-REPORT-WRITE.";
    }
}
