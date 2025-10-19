using IdentityServer4;
using IdentityServer4.Models;
using System.Collections.Generic;

namespace ecommerce.IdentityServer
{
    // ⚠️ GÜVENLİK NOTU ⚠️
    // UYARI: Aşağıdaki secret'lar PLACEHOLDER'dır!
    // Gerçek secret'lar için User Secrets veya Environment Variables kullanın!
    //
    // Kurulum: README.md dosyasındaki "User Secrets Kurulumu" bölümüne bakın
    //
    // Güçlü secret oluşturmak için:
    // PowerShell: [System.Web.Security.Membership]::GeneratePassword(64, 10)
    // Linux/Mac: openssl rand -base64 64
    
    public static class Config
    {
        public static IEnumerable<ApiResource> ApiResources => new ApiResource[]
        {
            new ApiResource("ResourceCatalog"){Scopes={"CatalogFullPermission","CatalogReadPermission"}},
            new ApiResource("ResourceOcelot"){Scopes={"OcelotFullPermission"}},
            new ApiResource("ResourceImage"){Scopes={"ImageFullPermission"}},
            new ApiResource("ResourceMessage"){Scopes={"MessageFullPermission"}},
            new ApiResource(IdentityServerConstants.LocalApi.ScopeName)
        };

        public static IEnumerable<IdentityResource> IdentityResources => new IdentityResource[]
        {
            new IdentityResources.OpenId(),
            new IdentityResources.Email(),
            new IdentityResources.Profile()
        };

        public static IEnumerable<ApiScope> ApiScopes => new ApiScope[]
        {
            new ApiScope("CatalogFullPermission","Catalog işlemlerinde ful yetki."),
            new ApiScope("CatalogReadPermission","Catalog işlemlerinde sadece okuma yetkisi."),
            new ApiScope("OcelotFullPermission","Ocelot işlemlerinde sadece okuma yetkisi."),
            new ApiScope("ImageFullPermission","Image işlemlerinde sadece okuma yetkisi."),
            new ApiScope("MessageFullPermission","Mesaj işlemlerinde sadece okuma yetkisi."),
            new ApiScope(IdentityServerConstants.LocalApi.ScopeName)
        };

        public static IEnumerable<Client> Clients => new Client[]
        {
            // Ziyaretçi
            new Client
            {
                ClientId="ecommerceVisitorId",
                ClientName="Ecommerce Visitors User",
                AllowedGrantTypes = GrantTypes.ClientCredentials,
                ClientSecrets = {new Secret("YOUR_CLIENT_SECRET_HERE".Sha256())},
                AllowedScopes = {"CatalogReadPermission", "CatalogFullPermission", "OcelotFullPermission" ,
                    "ImageFullPermission" ,"MessageFullPermission",
                IdentityServerConstants.LocalApi.ScopeName },
                AllowAccessTokensViaBrowser = true
            },
            
            // Yönetici
            new Client
            {
                ClientId="EcommerceManagerId",
                ClientName = "E Commerce Manager User",
                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                ClientSecrets = {new Secret("YOUR_CLIENT_SECRET_HERE".Sha256())},
                AllowedScopes = {"CatalogReadPermission", "CatalogFullPermission", "OcelotFullPermission" ,
                    "ImageFullPermission", "MessageFullPermission",

                    IdentityServerConstants.LocalApi.ScopeName,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile}
            },

            // Admin
            new Client
            {
                ClientId="EcommerceAdminId",
                ClientName="E Commerce Admin User",
                AllowedGrantTypes = GrantTypes.ResourceOwnerPassword,
                ClientSecrets = {new Secret("YOUR_CLIENT_SECRET_HERE".Sha256())},
                AllowedScopes = {"CatalogFullPermission","OcelotFullPermission","ImageFullPermission","MessageFullPermission" ,

                    IdentityServerConstants.LocalApi.ScopeName,
                    IdentityServerConstants.StandardScopes.Email,
                    IdentityServerConstants.StandardScopes.OpenId,
                    IdentityServerConstants.StandardScopes.Profile
                },
                AccessTokenLifetime=600
            }
        };
    }
}
