# OpenIddict

This solution is my exploration of OpenIddict, a library that aims to provide a **versatile solution** to implement **OpenID Connect client, server and token validation in any .NET application**. This exploration has been done by following the course [OpenIddict Authentication \& Authorization Made Easy in .NET](https://www.udemy.com/course/openiddict-with-net-the-ultimate-identity-adventure/).

## Section 1: Say Hello to OpenIddict (No Awkward Handshakes!)

### Why .NET Loves OpenIddict

1. It is built for .NET
2. It speaks the language of the web
   * Supports OAuth 2.0
   * Supports OpenId Connect
3. It is open source and community friendly
4. It handles all the tricky stuff out of the box
   * Authorisation
   * Refresh tokens
   * Security best practices
   * Social logins
   * Tokens
5. It is very customisable
   * Can add our own rules
   * Can change token contents
   * Can connect to other services
6. Saves time and headache
7. Makes our apps safe and modern

## Section 2: Prep Your Gear! (Before We Blast Off)

### OAuth 2.0: What's all the fuss about?

**Key Actors in the Drama**

Every good play has its cast of characters. In the OAuth 2.0 saga, we have four main roles. Each role has a crucial part to play in the secure flow of data.

* **Resource Owner**
  * This is you
  * The user who owns the protected sources (data) and can grant access
  * You are the boss of your data, always
* **Client**
  * The application (mobile, web, desktop) that wants to access the user's protected resources
  * It's the eager app, asking for permission
* **Authorization Server**
  * The bouncer of the club
  * This server issues access tokens after verifying the resource owner and getting their consent
  * OpenIddict shines in this role for .NET applications.
* **Resource Server**
  * The vault containing the protected data
  * This is typically your API or data store that the client wants to interact with, after presenting a valid token

### The Authorisation Code Flow: A Dance of Security

The Authorization Code Flow is the most common and secure OAuth 2.0 flow. Think of it as a well-choreographed dance, ensuring sensitive data is protected every step of the way.

**STEP 1: Redirect to Authorization Server**

> The Client politely asks the user to visit the Authorization Server to prove their identity and grant permission.

**STEP 2: User Login \& Consent**

> The user logs into the Authorization Server and if satisfied, grants the Client specific permissions to their data. No passwords shared with the Client!

**STEP 3: Authorization Code Back**

> The Authorization Server, now convinced, sends a short-lived authorization code back to the Client. This code is useless to anyone but the Client.

**STEP 4: Code for Tokens Exchange**

> The Client secretly exchanges this authorization code with the Authorization Server for shiny new access tokens (and sometimes refresh/ID tokens) via a secure back-channel.

**STEP 5: Access Token to API**

> Finally, the Client uses the access token to call the Resource Server's API, getting access to the user's protected data. Mission accomplished securely.

### The Holy Trinity of Tokens

On the world of OAuth 2.0 and OpenID Connect, not all tokens are created equal. Each plays a distinct role in ensuring secure and seamless interactions.

* **Access Token**
  * The workhorse!
  * This token grants access to protected API resources
  * It's short-lived, typically lasting minutes to hours, reducing the risk of compromise if intercepted
* **ID Token**
  * Your digital identity card!
  * Used with OpenID Connect
  * It contains authenticated user identity information
  * It proves who the user is to the client application
* **Refresh Token**
  * The long-distance runner!
  * This long-lived token is used to obtain new access tokens when the current one expires
  * This avoids the need for the user to re-authenticate repeatedly
  * Keep these extra secure

### OpenID Connect: Who Are You, Really?

* OAuth 2.0 does not tell us who the user is
  * A different protocol is required to tell us who the user is
    * OpenID Connect: OIDC
* Why is OAuth not enough?
  * OAuth 2.0 grants access to protected APIs
  * It doesn't tell you who the user is
  * There is no standard way to get user profile info
  * OAuth is like giving your app a passport
    * Great for access
    * Doesn't include the user's name, email or profile
  * You want the user to log in and say "Hi, I am <name>"
    * For that we use OpenID Connect
* OpenID Connect is an identity layer on top of OAuth
  * It uses OAuth flows
  * It uses an ID token
  * It uses JWT
  * It uses defined standard scoped like OpenID, profile, email
  * It optionally exposes a user info endpoint
  * Same flows, same token, but adds identity magic
* What is ID Token?
  * Example ID Token Claims
    ```JSON
    {
      "iss": "https://login.yourdomain.com",
      "sub": "user123",
      "aud": "my-client-app",
      "exp": 1710510000,
      "iat": 1710506400,
      "email": "username@email.com",
      "name": "firstname lastname"
    }
    ```
  * A typical structure of an ID Token
  * Contains essential claims about the authenticated user and the token itself
  * The claims inside the example JSON are standardised
    * Allowing your application to parse identity information consistently access different OIDC providers
  * This of it as a digitally signed profile card
    * Your app doesn't need to ask for user or password
    * It can just read the claims in the ID token
  * ISS is the issuer who is issued the token
  * SUB is the subject or user ID
    * It is unique per user
  * AUD is the audience
    * This is the client app
    * This is the part that wants to check is the user is authenticated
    * This will fill the EXP and IAT
  * EXP is the expiration time
  * IAT is the issue time
  * The email and name are the user claims
* OpenID Connect requires a scope
  * Without an OpenID scope, the server will return no ID Token
  * Without an OpenID scope, the application will just do plain authentication

### OAuth Flows: Picking the Right Ride for Your Journey

* Which flow should I use?
  * It is like choosing your starter project
  * Pick the wrong one, and it falls apart
  * There are four core OAuth 2.0 flows
  * Each OAuth flow is designed for specific scenarios to ensure secure authorization
  * **Flow 1: Authorization Code Flow (with PKCE)**
    * The gold standard for user-facing applications
    * PKCE stands for Proof Key for Code Exchange
    * It is the most secure and recommended flow for web and mobile applications where a user is present
    * Best for web/mobile apps with users
    * Supports PKCE for enhanced security
    * Returns Access, ID and Refresh Tokens
    * Requires redirect and user login UI
  * **Flow 2: Client Credentials Flow**
    * Ideal for server-to-server interactions
    * This is designed for machine-to-machine communication
    * No user login or interaction is involved
    * It is perfect for services that need to access resources on their own behalf
    * Authenticates using client_id and client_secret
    * Returns and Access Token only
    * Security is medium to high but not like PKCE
    * Secrets based and access based tokens only
  * **Flow 3: Resource Owner Password Flow (legacy)**
    * Use with caution, primarily for trusted internal systems
    * The Resource Owner Password Credentials (ROPC) flow is largely deprecated due to security concerns
    * Avoid using this flow in new public-facing applications
    * Can be useful in highly trusted internal applications
    * Sends username and password directly to the client
    * May return Access, ID and Refresh Tokens
  * **Flow 4: Refresh Token Flow**
    * Enables seamless token renewal without re-authentication
    * The Refresh Token Flow allows applications to obtain new access tokens without requiring the user to re-authenticate
    * This provides a seamless user experience while maintaining security
    * Used to review expired Access Tokens after initial login
    * Refresh tokens are typically long-lived
    * Requires the **offline_access** scope during initial authorization
    * Returns new Access and ID Tokens

## Section 3: Authentication Made Simple (No Sweat!)

- Login
- Authorization Code Flow
- Consent Screens
  - https://localhost:7138/connect/authorize?client_id=test-client&response_type=code&scope=openid%20profile%20api&redirect_uri=https://oauth.pstmn.io/v1/callback&code_challenge=abc123&code_challenge_method=plain
