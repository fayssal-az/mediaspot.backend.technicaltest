using Mediaspot.Api.DTOs;
using Mediaspot.Api.Responses;
using Mediaspot.Application;
using Mediaspot.Application.Assets.Commands.Archive;
using Mediaspot.Application.Assets.Commands.CreateAudio;
using Mediaspot.Application.Assets.Commands.CreateVideo;
using Mediaspot.Application.Assets.Commands.RegisterMediaFile;
using Mediaspot.Application.Assets.Commands.UpdateMetadata;
using Mediaspot.Application.Assets.Queries.GetById;
using Mediaspot.Application.Commands.CreateTitle;
using Mediaspot.Application.Commands.UpdateTitle;
using Mediaspot.Application.Queries.GetTitle;
using Mediaspot.Application.Queries.GetTitles;
using Mediaspot.Application.TranscodeJobs.Commands.Complete;
using Mediaspot.Application.TranscodeJobs.Commands.Create;
using Mediaspot.Application.TranscodeJobs.Commands.CreateAudio;
using Mediaspot.Application.TranscodeJobs.Commands.CreateVideo;
using Mediaspot.Application.TranscodeJobs.Commands.Fail;
using Mediaspot.Application.TranscodeJobs.Commands.Start;
using Mediaspot.Application.TranscodeJobs.Queries.GetById;
using Mediaspot.Application.TranscodeJobs.Queries.GetPendingJobs;
using Mediaspot.Infrastructure;
using Mediaspot.Infrastructure.Persistence;
using MediatR;
using Microsoft.AspNetCore.Mvc;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register Application layer services (including validators)
builder.Services.AddApplication();

// Register Infrastructure layer services
builder.Services.AddInfrastructure("Mediaspot.Backend.TechnicalTest");

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<MediaspotDbContext>();
    db.Database.EnsureCreated();
}

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.MapGet("/assets/{id:guid}", async (Guid id, ISender sender) =>
    {
        var requestedAsset = await sender.Send(new GetAssetByIdQuery(id));
        return Results.Ok(requestedAsset);
    })
    .WithName("GetAssetById")
    .WithOpenApi();

app.MapPost("/assets/video", async (CreateVideoAssetRequest request, ISender sender) =>
{
    var command = new CreateVideoAssetCommand(
        request.ExternalId,
        request.Title,
        request.Description,
        request.Language,
        request.DurationInSeconds,
        request.FilePath,
        request.FileSizeInBytes,
        request.VideoCodec,
        request.Resolution,
        request.FrameRate
    );

    var assetId = await sender.Send(command);
    return Results.Created($"/assets/{assetId}", new { Id = assetId });
})
.WithName("CreateVideoAsset")
.WithOpenApi();

app.MapPost("/assets/audio", async (CreateAudioAssetRequest request, ISender sender) =>
{
    var command = new CreateAudioAssetCommand(
        request.ExternalId,
        request.Title,
        request.Description,
        request.Language,
        request.DurationInSeconds,
        request.FilePath,
        request.FileSizeInBytes,
        request.Bitrate,
        request.SampleRate,
        request.Channels
    );

    var assetId = await sender.Send(command);
    return Results.Created($"/assets/{assetId}", new { Id = assetId });
})
.WithName("CreateAudioAsset")
.WithOpenApi();

app.MapPost("/assets/{id:guid}/files", async (Guid id, string path, double durationSeconds, ISender sender)
        => Results.Ok(new { mediaFileId = await sender.Send(new RegisterMediaFileCommand(id, path, durationSeconds)) }))
    .WithName("PostRegisterMediaFile")
    .WithOpenApi();

app.MapPut("/assets/{id:guid}/metadata", async (Guid id, UpdateMetadataRequest metadataDto, ISender sender) =>
    {
        await sender.Send(new UpdateMetadataCommand(id, metadataDto.Title, metadataDto.Description, metadataDto.Language));
        return Results.NoContent();
    })
    .WithName("PutUpdateMetadata")
    .WithOpenApi();

app.MapPost("/assets/{id:guid}/archive", async (Guid id, ISender sender) =>
    {
        await sender.Send(new ArchiveAssetCommand(id));
        return Results.NoContent();
    })
    .WithName("PostArchiveAsset")
    .WithOpenApi();

// Title endpoints
app.MapPost("api/titles", async ([FromBody] CreateTitleRequest request, ISender sender) =>
{
    try
    {
        var command = new CreateTitleCommand(
            request.Name,
            request.Description,
            request.ReleaseDate,
            request.Type
        );

        var titleId = await sender.Send(command);

        return Results.Created($"api/titles/{titleId}", new { Id = titleId });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { Error = ex.Message });
    }
})
.WithName("CreateTitle")
.WithTags("Titles")
.WithSummary("Create a new title")
.WithOpenApi();

app.MapPut("api/titles/{id:guid}", async (Guid id, [FromBody] UpdateTitleRequest request, ISender sender) =>
{
    try
    {
        var command = new UpdateTitleCommand(
            id,
            request.Name,
            request.Description,
            request.ReleaseDate,
            request.Type
        );

        await sender.Send(command);

        return Results.NoContent();
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { Error = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
    catch (InvalidOperationException ex)
    {
        return Results.Conflict(new { Error = ex.Message });
    }
})
.WithName("UpdateTitle")
.WithTags("Titles")
.WithSummary("Update an existing title")
.WithOpenApi();

app.MapGet("api/titles/{id:guid}", async (Guid id, ISender sender) =>
{
    var query = new GetTitleQuery(id);
    var title = await sender.Send(query);

    if (title is null)
    {
        return Results.NotFound(new { Error = $"Title with ID {id} was not found." });
    }

    var response = new TitleResponse(
        title.Id,
        title.Name,
        title.Description,
        title.ReleaseDate,
        title.Type.Value
    );

    return Results.Ok(response);
})
.WithName("GetTitle")
.WithTags("Titles")
.WithSummary("Get a title by ID")
.WithOpenApi();

app.MapGet("api/titles", async (ISender sender) =>
{
    var query = new GetTitlesQuery();
    var titles = await sender.Send(query);

    var response = titles.Select(title => new TitleResponse(
        title.Id,
        title.Name,
        title.Description,
        title.ReleaseDate,
        title.Type.Value
    )).ToList();

    return Results.Ok(response);
})
.WithName("GetTitles")
.WithTags("Titles")
.WithSummary("Get all titles")
.WithOpenApi();

// Transcode Job endpoints

app.MapPost("/transcodejobs/audio", async (CreateAudioTranscodeJobRequest request, ISender sender) =>
{
    try
    {
        var command = new CreateAudioTranscodeJobCommand(
            request.AssetId,
            request.MediaFileId,
            request.Preset
        );

        var jobId = await sender.Send(command);
        return Results.Created($"/transcodejobs/{jobId}", new { id = jobId });
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { Error = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
})
.WithName("CreateAudioTranscodeJob")
.WithTags("TranscodeJobs")
.WithSummary("Create a new audio transcode job")
.WithOpenApi();

app.MapPost("/transcodejobs/video", async (CreateVideoTranscodeJobRequest request, ISender sender) =>
{
    try
    {
        var command = new CreateVideoTranscodeJobCommand(
            request.AssetId,
            request.MediaFileId,
            request.Preset
        );

        var jobId = await sender.Send(command);
        return Results.Created($"/transcodejobs/{jobId}", new { id = jobId });
    }
    catch (KeyNotFoundException ex)
    {
        return Results.NotFound(new { Error = ex.Message });
    }
    catch (ArgumentException ex)
    {
        return Results.BadRequest(new { Error = ex.Message });
    }
})
.WithName("CreateVideoTranscodeJob")
.WithTags("TranscodeJobs")
.WithSummary("Create a new video transcode job")
.WithOpenApi();

app.MapGet("/transcodejobs/{id:guid}", async (Guid id, ISender sender) =>
    {
        var transcodeJob = await sender.Send(new GetTranscodeJobByIdQuery(id));
        return transcodeJob is not null ? Results.Ok(transcodeJob) : Results.NotFound();
    })
    .WithName("GetTranscodeJobById")
    .WithTags("TranscodeJobs")
    .WithOpenApi();

app.MapGet("/transcodejobs/pending", async (ISender sender) =>
    {
        var pendingJobs = await sender.Send(new GetPendingTranscodeJobsQuery());
        return Results.Ok(pendingJobs);
    })
    .WithName("GetPendingTranscodeJobs")
    .WithTags("TranscodeJobs")
    .WithOpenApi();

app.MapPost("/transcodejobs/{id:guid}/start", async (Guid id, ISender sender) =>
    {
        await sender.Send(new StartTranscodeJobCommand(id));
        return Results.NoContent();
    })
    .WithName("StartTranscodeJob")
    .WithTags("TranscodeJobs")
    .WithOpenApi();

app.MapPost("/transcodejobs/{id:guid}/complete", async (Guid id, ISender sender) =>
    {
        await sender.Send(new CompleteTranscodeJobCommand(id));
        return Results.NoContent();
    })
    .WithName("CompleteTranscodeJob")
    .WithTags("TranscodeJobs")
    .WithOpenApi();

app.MapPost("/transcodejobs/{id:guid}/fail", async (Guid id, ISender sender) =>
    {
        await sender.Send(new FailTranscodeJobCommand(id));
        return Results.NoContent();
    })
    .WithName("FailTranscodeJob")
    .WithTags("TranscodeJobs")
    .WithOpenApi();

app.Run();
app.Run();
