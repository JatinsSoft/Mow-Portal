let idleTimeout = null;

function initializeIdleTimeout(dotNetHelper, timeoutInMilliseconds) {
    const resetTimer = () => {
        if (idleTimeout)
            clearTimeout(idleTimeout);
        idleTimeout = setTimeout(() => {
            dotNetHelper.invokeMethodAsync('OnUserIdle');
        }, timeoutInMilliseconds);
    };

    // Reset the timer on user activity
    document.addEventListener('mousemove', resetTimer);
    document.addEventListener('keydown', resetTimer);
    document.addEventListener('click', resetTimer);

    // Start the timer initially
    resetTimer();
}