using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Extensions;
using AmazonCognito.Core.Models;
using AmazonCognito.Models.Enums;

namespace AmazonCognito.Models;

public record UserPoolClientType
{
    /// <summary>
    /// The ID of the user pool associated with the app client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UserPoolId")]
    public string? UserPoolId { get; init; }

    /// <summary>
    /// The name of the app client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientName")]
    public string? ClientName { get; init; }

    /// <summary>
    /// The ID of the app client.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientId")]
    public string? ClientId { get; init; }

    /// <summary>
    /// The app client secret.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientSecret")]
    public string? ClientSecret { get; init; }

    /// <summary>
    /// The date and time when the item was modified. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// The date and time when the item was created. Amazon Cognito returns this timestamp in UNIX epoch time format. Your SDK might render the output in a human-readable format like ISO 8601 or a Java Date object.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The refresh token time limit. After this limit expires, your user can't use their refresh token. To specify the time unit for RefreshTokenValidity as seconds, minutes, hours, or days, set a TokenValidityUnits value in your API request. For example, when you set RefreshTokenValidity as 10 and TokenValidityUnits as days, your user can refresh their session and retrieve new access and ID tokens for 10 days. The default time unit for RefreshTokenValidity in an API request is days. You can't set RefreshTokenValidity to 0. If you do, Amazon Cognito overrides the value with the default value of 30 da
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshTokenValidity")]
    public int? RefreshTokenValidity { get; init; }

    /// <summary>
    /// The access token time limit. After this limit expires, your user can't use their access token. To specify the time unit for AccessTokenValidity as seconds, minutes, hours, or days, set a TokenValidityUnits value in your API request. For example, when you set AccessTokenValidity to 10 and TokenValidityUnits to hours, your user can authorize access with their access token for 10 hours. The default time unit for AccessTokenValidity in an API request is hours. Valid range is displayed below in seconds. If you don't specify otherwise in the configuration of your app client, your access tokens are v
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessTokenValidity")]
    public int? AccessTokenValidity { get; init; }

    /// <summary>
    /// The ID token time limit. After this limit expires, your user can't use their ID token. To specify the time unit for IdTokenValidity as seconds, minutes, hours, or days, set a TokenValidityUnits value in your API request. For example, when you set IdTokenValidity as 10 and TokenValidityUnits as hours, your user can authenticate their session with their ID token for 10 hours. The default time unit for IdTokenValidity in an API request is hours. Valid range is displayed below in seconds. If you don't specify otherwise in the configuration of your app client, your ID tokens are valid for one hour.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("IdTokenValidity")]
    public int? IdTokenValidity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TokenValidityUnits")]
    public TokenValidityUnitsType? TokenValidityUnits { get; init; }

    /// <summary>
    /// The list of user attributes that you want your app client to have read access to. After your user authenticates in your app, their access token authorizes them to read their own attribute value for any attribute in this list. When you don't specify the ReadAttributes for your app client, your app can read the values of email_verified, phone_number_verified, and the standard attributes of your user pool. When your user pool app client has read access to these default attributes, ReadAttributes doesn't return any information. Amazon Cognito only populates ReadAttributes in the API response if yo
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ReadAttributes")]
    public IReadOnlyList<string>? ReadAttributes { get; init; }

    /// <summary>
    /// The list of user attributes that you want your app client to have write access to. After your user authenticates in your app, their access token authorizes them to set or modify their own attribute value for any attribute in this list. When you don't specify the WriteAttributes for your app client, your app can write the values of the Standard attributes of your user pool. When your user pool has write access to these default attributes, WriteAttributes doesn't return any information. Amazon Cognito only populates WriteAttributes in the API response if you have specified your own custom set of
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WriteAttributes")]
    public IReadOnlyList<string>? WriteAttributes { get; init; }

    /// <summary>
    /// The authentication flows that you want your user pool client to support. For each app client in your user pool, you can sign in your users with any combination of one or more flows, including with a user name and Secure Remote Password (SRP), a user name and password, or a custom authentication process that you define with Lambda functions. If you don't specify a value for ExplicitAuthFlows, your app client supports ALLOW_REFRESH_TOKEN_AUTH, ALLOW_USER_SRP_AUTH, and ALLOW_CUSTOM_AUTH. The values for authentication flow options include the following. ALLOW_USER_AUTH: Enable selection-based sign
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExplicitAuthFlows")]
    public IReadOnlyList<ExplicitAuthFlow>? ExplicitAuthFlows { get; init; }

    /// <summary>
    /// A list of provider names for the identity providers (IdPs) that are supported on this client. The following are supported: COGNITO, Facebook, Google, SignInWithApple, and LoginWithAmazon. You can also specify the names that you configured for the SAML and OIDC IdPs in your user pool, for example MySAMLIdP or MyOIDCIdP. This parameter sets the IdPs that managed login will display on the login page for your app client. The removal of COGNITO from this list doesn't prevent authentication operations for local users with the user pools API in an Amazon Web Services SDK. The only way to prevent SDK-
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedIdentityProviders")]
    public IReadOnlyList<string>? SupportedIdentityProviders { get; init; }

    /// <summary>
    /// A list of allowed redirect (callback) URLs for the IdPs. A redirect URI must: Be an absolute URI. Be registered with the authorization server. Not include a fragment component. See OAuth 2.0 - Redirection Endpoint. Amazon Cognito requires HTTPS over HTTP for callback URLs to http://localhost, http://127.0.0.1 and http://[::1]. These callback URLs are for testing purposes only. You can specify custom TCP ports for your callback URLs. App callback URLs such as myapp://example are also supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CallbackURLs")]
    public IReadOnlyList<string>? CallbackUrLs { get; init; }

    /// <summary>
    /// A list of allowed logout URLs for the IdPs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LogoutURLs")]
    public IReadOnlyList<string>? LogoutUrLs { get; init; }

    /// <summary>
    /// The default redirect URI. Must be in the CallbackURLs list. A redirect URI must: Be an absolute URI. Be registered with the authorization server. Not include a fragment component. See OAuth 2.0 - Redirection Endpoint. Amazon Cognito requires HTTPS over HTTP for callback URLs to http://localhost, http://127.0.0.1 and http://[::1]. These callback URLs are for testing purposes only. You can specify custom TCP ports for your callback URLs. App callback URLs such as myapp://example are also supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DefaultRedirectURI")]
    public string? DefaultRedirectUri { get; init; }

    /// <summary>
    /// The OAuth grant types that you want your app client to generate. To create an app client that generates client credentials grants, you must add client_credentials as the only allowed OAuth flow. code Use a code grant flow, which provides an authorization code as the response. This code can be exchanged for access tokens with the /oauth2/token endpoint. implicit Issue the access token (and, optionally, ID token, based on scopes) directly to your user. client_credentials Issue the access token from the /oauth2/token endpoint directly to a non-person user using a combination of the client ID and
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedOAuthFlows")]
    public IReadOnlyList<AllowedOAuthFlow>? AllowedOAuthFlows { get; init; }

    /// <summary>
    /// The OAuth 2.0 scopes that you want your app client to support. Can include standard OAuth scopes like phone, email, openid, and profile. Can also include the aws.cognito.signin.user.admin scope that authorizes user profile self-service operations and custom scopes from resource servers.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedOAuthScopes")]
    public IReadOnlyList<string>? AllowedOAuthScopes { get; init; }

    /// <summary>
    /// Set to true to use OAuth 2.0 authorization server features in your app client. This parameter must have a value of true before you can configure the following features in your app client. CallBackURLs: Callback URLs. LogoutURLs: Sign-out redirect URLs. AllowedOAuthScopes: OAuth 2.0 scopes. AllowedOAuthFlows: Support for authorization code, implicit, and client credentials OAuth 2.0 grants. To use authorization server features, configure one of these features in the Amazon Cognito console or set AllowedOAuthFlowsUserPoolClient to true in a CreateUserPoolClient or UpdateUserPoolClient API reques
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AllowedOAuthFlowsUserPoolClient")]
    public bool? AllowedOAuthFlowsUserPoolClient { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AnalyticsConfiguration")]
    public AnalyticsConfigurationType? AnalyticsConfiguration { get; init; }

    /// <summary>
    /// When ENABLED, suppresses messages that might indicate a valid user exists when someone attempts sign-in. This parameters sets your preference for the errors and responses that you want Amazon Cognito APIs to return during authentication, account confirmation, and password recovery when the user doesn't exist in the user pool. When set to ENABLED and the user doesn't exist, authentication returns an error indicating either the username or password was incorrect. Account confirmation and password recovery return a response indicating a code was sent to a simulated destination. When set to LEGACY
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreventUserExistenceErrors")]
    public PreventUserExistenceErrors? PreventUserExistenceErrors { get; init; }

    /// <summary>
    /// Indicates whether token revocation is activated for the user pool client. When you create a new user pool client, token revocation is activated by default.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnableTokenRevocation")]
    public bool? EnableTokenRevocation { get; init; }

    /// <summary>
    /// When EnablePropagateAdditionalUserContextData is true, Amazon Cognito accepts an IpAddress value that you send in the UserContextData parameter. The UserContextData parameter sends information to Amazon Cognito threat protection for risk analysis. You can send UserContextData when you sign in Amazon Cognito native users with the InitiateAuth and RespondToAuthChallenge API operations. When EnablePropagateAdditionalUserContextData is false, you can't send your user's source IP address to Amazon Cognito threat protection with unauthenticated API operations. EnablePropagateAdditionalUserContextDat
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EnablePropagateAdditionalUserContextData")]
    public bool? EnablePropagateAdditionalUserContextData { get; init; }

    /// <summary>
    /// Amazon Cognito creates a session token for each API request in an authentication flow. AuthSessionValidity is the duration, in minutes, of that session token. Your user pool native user must respond to each authentication challenge before the session expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AuthSessionValidity")]
    public int? AuthSessionValidity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RefreshTokenRotation")]
    public RefreshTokenRotationType? RefreshTokenRotation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UserPoolClientType? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return UserPoolId.ValueEquals(other.UserPoolId)
            && ClientName.ValueEquals(other.ClientName)
            && ClientId.ValueEquals(other.ClientId)
            && ClientSecret.ValueEquals(other.ClientSecret)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && CreationDate.ValueEquals(other.CreationDate)
            && RefreshTokenValidity.ValueEquals(other.RefreshTokenValidity)
            && AccessTokenValidity.ValueEquals(other.AccessTokenValidity)
            && IdTokenValidity.ValueEquals(other.IdTokenValidity)
            && TokenValidityUnits.ValueEquals(other.TokenValidityUnits)
            && ReadAttributes.ValueEquals(other.ReadAttributes)
            && WriteAttributes.ValueEquals(other.WriteAttributes)
            && ExplicitAuthFlows.ValueEquals(other.ExplicitAuthFlows)
            && SupportedIdentityProviders.ValueEquals(other.SupportedIdentityProviders)
            && CallbackUrLs.ValueEquals(other.CallbackUrLs)
            && LogoutUrLs.ValueEquals(other.LogoutUrLs)
            && DefaultRedirectUri.ValueEquals(other.DefaultRedirectUri)
            && AllowedOAuthFlows.ValueEquals(other.AllowedOAuthFlows)
            && AllowedOAuthScopes.ValueEquals(other.AllowedOAuthScopes)
            && AllowedOAuthFlowsUserPoolClient.ValueEquals(other.AllowedOAuthFlowsUserPoolClient)
            && AnalyticsConfiguration.ValueEquals(other.AnalyticsConfiguration)
            && PreventUserExistenceErrors.ValueEquals(other.PreventUserExistenceErrors)
            && EnableTokenRevocation.ValueEquals(other.EnableTokenRevocation)
            && EnablePropagateAdditionalUserContextData.ValueEquals(other.EnablePropagateAdditionalUserContextData)
            && AuthSessionValidity.ValueEquals(other.AuthSessionValidity)
            && RefreshTokenRotation.ValueEquals(other.RefreshTokenRotation)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(UserPoolId);
        hash.AddValue(ClientName);
        hash.AddValue(ClientId);
        hash.AddValue(ClientSecret);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(CreationDate);
        hash.AddValue(RefreshTokenValidity);
        hash.AddValue(AccessTokenValidity);
        hash.AddValue(IdTokenValidity);
        hash.AddValue(TokenValidityUnits);
        hash.AddValue(ReadAttributes);
        hash.AddValue(WriteAttributes);
        hash.AddValue(ExplicitAuthFlows);
        hash.AddValue(SupportedIdentityProviders);
        hash.AddValue(CallbackUrLs);
        hash.AddValue(LogoutUrLs);
        hash.AddValue(DefaultRedirectUri);
        hash.AddValue(AllowedOAuthFlows);
        hash.AddValue(AllowedOAuthScopes);
        hash.AddValue(AllowedOAuthFlowsUserPoolClient);
        hash.AddValue(AnalyticsConfiguration);
        hash.AddValue(PreventUserExistenceErrors);
        hash.AddValue(EnableTokenRevocation);
        hash.AddValue(EnablePropagateAdditionalUserContextData);
        hash.AddValue(AuthSessionValidity);
        hash.AddValue(RefreshTokenRotation);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
