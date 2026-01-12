using System;
using System.Threading.Tasks;
using Volo.Abp.Data;
using Volo.Abp.DependencyInjection;
using Volo.Abp.Domain.Repositories;
using Volo.Abp.Uow;

namespace Tx360_Dashboard_API.Strategies;

/* Creates initial strategy data for testing and demonstration purposes.
 */
public class StrategyDataSeedContributor : IDataSeedContributor, ITransientDependency
{
    private readonly IRepository<Strategy, int> _strategyRepository;

    public StrategyDataSeedContributor(IRepository<Strategy, int> strategyRepository)
    {
        _strategyRepository = strategyRepository;
    }

    [UnitOfWork]
    public virtual async Task SeedAsync(DataSeedContext context)
    {
        // Check if strategies already exist
        if (await _strategyRepository.GetCountAsync() > 0)
        {
            return;
        }

        var now = DateTime.UtcNow;

        // Sample Strategy 1: Digital Transformation
        var strategy1 = new Strategy(
            title: "Digital Transformation Initiative",
            responsibleName: "Ahmed Al-Mansouri",
            timePeriodFrom: now.AddMonths(-6),
            timePeriodTo: now.AddMonths(6),
            description: "Comprehensive digital transformation strategy to modernize business processes and enhance customer experience."
        );
        strategy1.UpdateProgress(45);
        strategy1.UpdateStatus("inProgress");
        await _strategyRepository.InsertAsync(strategy1);

        // Sample Strategy 2: Market Expansion
        var strategy2 = new Strategy(
            title: "Regional Market Expansion",
            responsibleName: "Fatima Al-Zahra",
            timePeriodFrom: now.AddMonths(-3),
            timePeriodTo: now.AddMonths(9),
            description: "Strategic plan to expand business operations into new regional markets and increase market share."
        );
        strategy2.UpdateProgress(25);
        strategy2.UpdateStatus("active");
        await _strategyRepository.InsertAsync(strategy2);

        // Sample Strategy 3: Sustainability Program
        var strategy3 = new Strategy(
            title: "Sustainability and Environmental Program",
            responsibleName: "Mohammed Al-Rashid",
            timePeriodFrom: now,
            timePeriodTo: now.AddMonths(12),
            description: "Long-term sustainability strategy focused on reducing carbon footprint and implementing green technologies."
        );
        strategy3.UpdateProgress(10);
        strategy3.UpdateStatus("draft");
        await _strategyRepository.InsertAsync(strategy3);

        // Sample Strategy 4: Customer Retention
        var strategy4 = new Strategy(
            title: "Customer Retention Enhancement",
            responsibleName: "Sara Al-Mahmoud",
            timePeriodFrom: now.AddMonths(-12),
            timePeriodTo: now.AddMonths(-1),
            description: "Program to improve customer satisfaction and reduce churn rate through enhanced service delivery."
        );
        strategy4.UpdateProgress(100);
        strategy4.UpdateStatus("completed");
        await _strategyRepository.InsertAsync(strategy4);

        // Sample Strategy 5: Technology Upgrade
        var strategy5 = new Strategy(
            title: "IT Infrastructure Modernization",
            responsibleName: "Khalid Al-Dosari",
            timePeriodFrom: now.AddMonths(-2),
            timePeriodTo: now.AddMonths(10),
            description: "Upgrade and modernization of IT infrastructure to support business growth and improve operational efficiency."
        );
        strategy5.UpdateProgress(30);
        strategy5.UpdateStatus("active");
        await _strategyRepository.InsertAsync(strategy5);
    }
}

