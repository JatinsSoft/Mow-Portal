window.FileUtil = {
    saveAsFile: function (filename, bytesBase64) {
        var link = document.createElement('a');
        link.download = filename;
        link.href = "data:application/octet-stream;base64," + bytesBase64;
        document.body.appendChild(link); // Required for Firefox
        link.click();
        document.body.removeChild(link);
    },

    downloadFile: function (url) {
        const link = document.createElement('a');
        link.href = url;
        link.download = ''; // Optional: specify the filename
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    },
    saveFile: function (fileBytes, fileName, mimeType) {
        const blob = new Blob([new Uint8Array(fileBytes)], { type: mimeType });
        const url = URL.createObjectURL(blob);
        const anchor = document.createElement('a');
        anchor.href = url;
        anchor.download = fileName;
        document.body.appendChild(anchor);
        anchor.click();
        document.body.removeChild(anchor);
        URL.revokeObjectURL(url); // Clean up the object URL
    },
    jsonToCsv: function (jsonArray) {
        if (!Array.isArray(jsonArray) || jsonArray.length === 0) return '';
        const headers = Object.keys(jsonArray[0]);
        const csv = [headers.join(','), ...jsonArray.map(row =>
            headers.map(f => `"${String(row[f] ?? '').replace(/"/g, '""')}"`).join(',')
        )].join('\r\n');
        const csvBytes = new TextEncoder().encode(csv);
        let binary = '';
        csvBytes.forEach(b => binary += String.fromCharCode(b));
        return btoa(binary);
    },
    downloadByteArray: function (byteArray, fileName) {
        fileName = decodeURIComponent(fileName);
        // Create a Blob from the byte array
        let blob = new Blob([byteArray], { type: "application/octet-stream" }); // Generic MIME type

        // Create a download link
        let link = document.createElement("a");
        link.href = URL.createObjectURL(blob);
        link.download = fileName; // Let the user define file name & extension

        // Trigger download
        document.body.appendChild(link);
        link.click();

        // Cleanup
        document.body.removeChild(link);
        URL.revokeObjectURL(link.href);
    }
};