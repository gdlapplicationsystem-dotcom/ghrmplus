

const initOptions = {
    url: ApiRoutesConstants.AUTH_PATH,
    realm: $('#authServerProfile').val(),
    clientId: $('#authClientId').val(),
    onLoad: 'check-sso',
    silentCheckSsoRedirectUri: window.location.origin + '/account/SilentcheckSSO'
}

const keycloak = Keycloak(initOptions);

async function getUserInfo(userInfoEndPoint, token) {
    const result = await fetch(userInfoEndPoint, {
        method: 'get',
        headers: new Headers({
            'Authorization': 'Bearer ' + token,
            'Content-Type': 'application/x-www-form-urlencoded'
        })

    });
    const user = await result.json();
    return user;
}

if (!window.location.href.includes("/ExcelImport/") && !window.location.href.includes("/TempDeleteLater/")) {

keycloak.init({ onLoad: initOptions.onLoad }).then((auth) => {
    if (!auth) {
        console.log('Authentication Failed')
        window.location = '/account/LogOff';
    } else {
        console.log('Authenticated', auth);
        console.log('keycloak', keycloak);
        window.keycloak = keycloak;

        var userInfoEndPoint = `${ApiRoutesConstants.AUTH_PATH}/realms/${$('#authServerProfile').val()}/protocol/openid-connect/userinfo`;

        var token = keycloak.token;

        Cookies.set(CookieConstants.CURRENT_LOGGED_IN_ACCESSTOKEN, token, { expires: 7 })

        setInterval(() => {
            //let TokenExpired = keycloak.isTokenExpired();
            //console.log(`TokenExpired => ${TokenExpired}`);
            
            keycloak.updateToken(30).then((refreshed) => {
                  
                

                if (refreshed) {
                    console.info('Token refreshed' + refreshed);
                    Cookies.set(CookieConstants.CURRENT_LOGGED_IN_ACCESSTOKEN, keycloak.token, { expires: 7 })
                } else {
                    console.info('Token not refreshed, valid for '
                        + Math.round(keycloak.tokenParsed.exp + keycloak.timeSkew - new Date().getTime() / 1000) + ' seconds');

                }
            }).catch(() => {
                console.error('Failed to refresh token');
            });
           
        }, 6000)
    }
}).catch(() => {
    console.error("Authenticated Failed");
    window.location = '/account/LogOff'
});;

}


