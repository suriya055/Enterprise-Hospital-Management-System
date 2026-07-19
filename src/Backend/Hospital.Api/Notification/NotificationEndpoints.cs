using Hospital.Application.Authorization;
using Hospital.Application.Notification.Models;
using Hospital.Domain.Notification.Common;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Hospital.Api.Notification;

public static class NotificationEndpoints
{
    public static IEndpointRouteBuilder MapNotificationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        RouteGroupBuilder notificationGroup = endpoints.MapGroup("api/v1/notification")
            .WithTags("Notifications & External Integrations Subsystem");

        // --- Notification Messages Log ---
        notificationGroup.MapGet("/messages", (NotificationStatus? status) =>
        {
            var list = new List<NotificationMessageDto>
            {
                new NotificationMessageDto(
                    Guid.NewGuid(),
                    "patient@example.com",
                    NotificationChannel.Email,
                    "APPOINTMENT_CONFIRMATION",
                    "Appointment Confirmation for John Doe",
                    "Dear John Doe, your appointment with Dr. Sarah Jenkins is confirmed for 2026-07-20 10:00 AM.",
                    NotificationStatus.Delivered,
                    1,
                    3,
                    null,
                    DateTimeOffset.UtcNow),
            };
            return Results.Ok(list);
        })
        .WithName("GetNotifications")
        .RequireAuthorization(Permissions.Notification.Read);

        // --- Send Notification ---
        notificationGroup.MapPost("/send", (SendNotificationRequest request) =>
        {
            var dto = new NotificationMessageDto(
                Guid.NewGuid(),
                request.RecipientContact,
                request.Channel,
                request.TemplateCode,
                request.Subject,
                request.BodyContent,
                NotificationStatus.Pending,
                0,
                3,
                null,
                null);
            return Results.Created($"/api/v1/notification/messages/{dto.Id}", dto);
        })
        .WithName("SendNotification")
        .RequireAuthorization(Permissions.Notification.Send);

        // --- Notification Templates ---
        notificationGroup.MapGet("/templates", () =>
        {
            var templates = new List<NotificationTemplateDto>
            {
                new NotificationTemplateDto(
                    Guid.NewGuid(),
                    "APPOINTMENT_CONFIRMATION",
                    "Appointment Confirmation",
                    TemplateCategory.Appointment,
                    NotificationChannel.Email,
                    "Appointment Confirmation for {PatientName}",
                    "Dear {PatientName}, your appointment with Dr. {DoctorName} is confirmed for {AppointmentTime}.",
                    "en-US"),
            };
            return Results.Ok(templates);
        })
        .WithName("GetNotificationTemplates")
        .RequireAuthorization(Permissions.Notification.ManageTemplates);

        // --- Retry DLQ Notification ---
        notificationGroup.MapPost("/dlq/retry", (Guid notificationId) =>
        {
            var dto = new NotificationMessageDto(
                notificationId,
                "patient@example.com",
                NotificationChannel.Email,
                "APPOINTMENT_CONFIRMATION",
                "Appointment Confirmation for John Doe",
                "Dear John Doe, your appointment with Dr. Sarah Jenkins is confirmed.",
                NotificationStatus.Pending,
                0,
                3,
                DateTimeOffset.UtcNow,
                null);
            return Results.Ok(dto);
        })
        .WithName("RetryDeadLetteredNotification")
        .RequireAuthorization(Permissions.Notification.RetryDlq);

        // --- HL7 Integration Status ---
        notificationGroup.MapGet("/integrations/hl7", () =>
        {
            var list = new List<Hl7IntegrationDto>
            {
                new Hl7IntegrationDto(
                    Guid.NewGuid(),
                    IntegrationProtocol.HL7v2,
                    "ADT^A08",
                    "MSH|^~\\&|EMR|HOSPITAL|LAB|HOSPITAL|20260719||ADT^A08|MSG00001|P|2.5",
                    true,
                    DateTimeOffset.UtcNow),
            };
            return Results.Ok(list);
        })
        .WithName("GetHl7IntegrationMessages")
        .RequireAuthorization(Permissions.Notification.ReadIntegrations);

        return endpoints;
    }
}
