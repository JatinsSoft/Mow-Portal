function downloadFileFromByteArray(options) {
    const { ByteArray, FileName, ContentType } = options;

    const byteCharacters = atob(ByteArray);
    const byteNumbers = new Array(byteCharacters.length);

    for (let i = 0; i < byteCharacters.length; i++) {
        byteNumbers[i] = byteCharacters.charCodeAt(i);
    }

    const byteArray = new Uint8Array(byteNumbers);
    const blob = new Blob([byteArray], { type: ContentType });

    const link = document.createElement('a');
    link.href = URL.createObjectURL(blob);
    link.download = FileName;
    link.click();
    URL.revokeObjectURL(link.href);
}
