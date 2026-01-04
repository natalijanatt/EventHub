namespace EventHub.Api.App.Routes;

public static class RouteRegistrar
{
    public static void MapAll(WebApplication app)
    {
        VenueRoutes.Map(app);
        EventRoutes.Map(app);
        AttendeeRoutes.Map(app);
        ReservationRoutes.Map(app);
        DevRoutes.Map(app);
    }
}
