using Microsoft.AspNetCore.Mvc;
using Pulse.Core.Enums;
using Pulse.Infrastructure.Connectors;
using Pulse.Infrastructure.Repositories;

namespace Pulse.Api.Controllers;

[ApiController]
[Route("api/connectors")]
public class ConnectorsController : ControllerBase
{
    private readonly GmailConnector gmailConnector;
    private readonly SlackConnector slackConnector;
    private readonly IMessageRepository messageRepository;

    public ConnectorsController(
        GmailConnector gmailConnector,
        SlackConnector slackConnector,
        IMessageRepository messageRepository)
    {
        this.gmailConnector = gmailConnector;
        this.slackConnector = slackConnector;
        this.messageRepository = messageRepository;
    }

    [HttpGet("status")]
    public async Task<IActionResult> GetStatus(CancellationToken cancellationToken)
    {
        var gmailCount = await messageRepository.CountBySourceAsync(MessageSource.Gmail, cancellationToken);
        var slackCount = await messageRepository.CountBySourceAsync(MessageSource.Slack, cancellationToken);

        return Ok(new
        {
            gmail = new
            {
                connected = gmailConnector.IsConnected,
                lastSync = gmailConnector.LastSync,
                messageCount = gmailCount
            },
            slack = new
            {
                connected = slackConnector.IsConnected,
                workspace = slackConnector.Workspace,
                channelCount = slackConnector.ChannelCount,
                messageCount = slackCount
            }
        });
    }

    [HttpPost("gmail/connect")]
    public IActionResult ConnectGmail()
    {
        return Ok(new { redirectUrl = gmailConnector.CreateAuthorizationUrl() });
    }

    [HttpPost("slack/test")]
    public async Task<IActionResult> TestSlack(CancellationToken cancellationToken)
    {
        var result = await slackConnector.TestAsync(cancellationToken);
        return result.Success ? Ok(result) : StatusCode(StatusCodes.Status503ServiceUnavailable, result);
    }
}
