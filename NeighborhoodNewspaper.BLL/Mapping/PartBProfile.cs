using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using NeighborhoodNewspaper.DAL;
using NeighborhoodNewspaper.DTO;

namespace NeighborhoodNewspaper.BLL.Mapping;

public class PartBProfile : Profile
{
    public PartBProfile()
    {
        // AdSizes
        CreateMap<AdSize, AdSizeDto>();
        CreateMap<AdSizePostDto, AdSize>();
        CreateMap<AdSizeUpdateDto, AdSize>();

        // Placements
        CreateMap<Placement, PlacementDto>();
        CreateMap<PlacementPostDto, Placement>();
        CreateMap<PlacementUpdateDto, Placement>();

        // PriceRates
        CreateMap<PriceRate, PriceRateDto>();
        CreateMap<PriceRatePostDto, PriceRate>();
        CreateMap<PriceRateUpdateDto, PriceRate>();

        // Issues
        CreateMap<Issue, IssueDto>();
        CreateMap<IssuePostDto, Issue>();
        CreateMap<IssueUpdateDto, Issue>();

        // IssuePlacements
        CreateMap<IssuePlacement, IssuePlacementDto>();
        CreateMap<IssuePlacementPostDto, IssuePlacement>();
        CreateMap<IssuePlacementUpdateDto, IssuePlacement>();

        // Notifications
        CreateMap<Notification, NotificationDto>();
        CreateMap<NotificationPostDto, Notification>();
        CreateMap<NotificationUpdateDto, Notification>();

        // BillingDocuments
        CreateMap<BillingDocument, BillingDocumentDto>();
        CreateMap<BillingDocumentPostDto, BillingDocument>();
        CreateMap<BillingDocumentUpdateDto, BillingDocument>();

        // BillingLines
        CreateMap<BillingLine, BillingLineDto>();
        CreateMap<BillingLinePostDto, BillingLine>();
        CreateMap<BillingLineUpdateDto, BillingLine>();
    }
}