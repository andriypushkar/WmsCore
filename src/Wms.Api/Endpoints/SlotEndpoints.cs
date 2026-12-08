using Microsoft.AspNetCore.Http.HttpResults;
using Wms.Application.Interfaces;
using Wms.Application.Models;
using Wms.Domain.Entities;

namespace Wms.Api.Endpoints
{
    public static class SlotEndpoints
    {
        public static IEndpointRouteBuilder MapSlotEndpoints(this IEndpointRouteBuilder app)
        {

            var slotsGroup = app.MapGroup("/api/slots");

            //GET / api / slots → returns 200 OK with all slots.
            slotsGroup.MapGet("/", GetAllSlots);

            //GET /api/slots/{slotCode} → returns 200 OK if found, or 404 Not Found if missing.
            slotsGroup.MapGet("/{slotCode}", GetSlotByCode);

            //POST /api/slots/{slotCode}/ place → accepts a Product JSON body, calls
            //IInventoryService.PlaceProductInSlotAsync(slot, product, ct) , and returns 404 Not Found
            //(missing slot), 200 OK (placed), or 400 Bad Request (cannot be placed) with the /PlacementResult .
            slotsGroup.MapPost("/{slotCode}/place", PlaceProductInSlot);

            return app;
        }

        private static async Task<Results<Ok<PlacementResult>, NotFound<string>, BadRequest<PlacementResult>>> PlaceProductInSlot(
            string slotCode,
            Product product,
            IWarehouseSlotStore store,
            IInventoryService inventoryService,
            CancellationToken ct)   
        {
            var slot = await store.FindSlotAsync(slotCode, ct);
            if (slot == null)
            {
                return TypedResults.NotFound($"Slot {slotCode} not found.");
            }

            var result = await inventoryService.PlaceProductInSlotAsync(slot, product, ct);
            if (result.Success)
            {
                await store.SaveChangesAsync(ct);
            }
            return result.Success
                ? TypedResults.Ok(result)
                : TypedResults.BadRequest(result);
        }

        private static async Task<Results<Ok<WarehouseSlot>, NotFound<string>>> GetSlotByCode(
            string slotCode,
            IWarehouseSlotStore store,
            CancellationToken ct
            )
        {
            var slot = await store.FindSlotAsync(slotCode, ct);
            return slot is not null
                ? TypedResults.Ok(slot)
                : TypedResults.NotFound($"Slot {slotCode} not found.");
        }

        private static async Task<Ok<IReadOnlyList<WarehouseSlot>>> GetAllSlots(
            IWarehouseSlotStore store,
            CancellationToken ct
            )
        {
            IReadOnlyList<WarehouseSlot> slots = await store.GetAllWarehouseSlotsAsync(ct);
            return TypedResults.Ok(slots);
        }
    }
}
