// Set a cookie with attributes
function setAuthCookie(name, value, days) {
    let expires = "";
    if (days) {
        let date = new Date();
        date.setTime(date.getTime() + (days * 24 * 60 * 60 * 1000));
        expires = "; expires=" + date.toUTCString();
    }
    document.cookie = `${name}=${encodeURIComponent(value)}${expires}; path=/; secure; SameSite=Strict;`;
}

// Get a cookie by name
function getAuthCookie(name) {
    let nameEQ = `${name}=`;
    let cookiesArray = document.cookie.split(';');
    for (let i = 0; i < cookiesArray.length; i++) {
        let cookie = cookiesArray[i].trim();
        if (cookie.indexOf(nameEQ) == 0) return decodeURIComponent(cookie.substring(nameEQ.length));
    }
    return null;
}

// Delete a cookie by name
function deleteAuthCookie(name) {
    document.cookie = `${name}=; Max-Age=-99999999; path=/; secure; SameSite=Strict;`;
}
