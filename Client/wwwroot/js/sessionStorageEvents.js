let authTokenRemovalHandler;

export function watchAuthTokenRemoval(dotNetReference) {
    stopWatchingAuthTokenRemoval();

    authTokenRemovalHandler = event => {
        if (event.key === "authToken" && event.newValue === null) {
            dotNetReference.invokeMethodAsync("OnAuthTokenRemoved");
        }
    };

    window.addEventListener("storage", authTokenRemovalHandler);
}

export function stopWatchingAuthTokenRemoval() {
    if (authTokenRemovalHandler) {
        window.removeEventListener("storage", authTokenRemovalHandler);
        authTokenRemovalHandler = undefined;
    }
}
