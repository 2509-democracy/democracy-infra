using Pulumi;
using Pulumi.Cloudflare;
using Pulumi.Cloudflare.Inputs;
using System.Collections.Generic;

return await Deployment.RunAsync(() =>
{
    var config = new Pulumi.Config();
    var accountId = config.RequireSecret("accountId");
    var supabaseUrl = config.RequireSecret("supabaseUrl");
    var supabaseAnonKey = config.RequireSecret("supabaseAnonKey");

    var pagesProject = new PagesProject("nextjs-pages-project", new PagesProjectArgs
    {
        AccountId = accountId,
        Name = "nextjs-pages-project",
        ProductionBranch = "main",
        Source = new PagesProjectSourceArgs
        {
            Type = "github",
            Config = new PagesProjectSourceConfigArgs
            {
                Owner = "2509-democracy",
                RepoName = "democracy-next",
                ProductionBranch = "main",
                PrCommentsEnabled = true,
                DeploymentsEnabled = true,
                ProductionDeploymentEnabled = true
            }
        },
        BuildConfig = new PagesProjectBuildConfigArgs
        {
            BuildCommand = "npx @cloudflare/next-on-pages@1",
            DestinationDir = ".vercel/output/static",
            RootDir = "/",
        },
        DeploymentConfigs = new PagesProjectDeploymentConfigsArgs
        {
            Production = new PagesProjectDeploymentConfigsProductionArgs
            {
                CompatibilityFlags = new[] { "nodejs_compat" },
                EnvironmentVariables = new InputMap<object>
                {
                    { "NEXT_PUBLIC_SUPABASE_URL", supabaseUrl },
                    { "NEXT_PUBLIC_SUPABASE_ANON_KEY", supabaseAnonKey }
                }
            }
        }
    });

    var bucketName = "idea-images";
    var r2Bucket = new Pulumi.Cloudflare.R2Bucket("r2Bucket", new Pulumi.Cloudflare.R2BucketArgs
    {
        AccountId = accountId,
        Name = bucketName,
    });


    return new Dictionary<string, object?>
    {
        ["pagesProjectSubdomain"] = pagesProject.Subdomain,
    };

});
