window.getFiles = (inputId) => {
    const input = document.getElementById(inputId);
    if (input.files) {
        const files = [];
        for (let i = 0; i < input.files.length; i++) {
            files.push(input.files[i]);
        }
        return files;
    }
    return [];
};
window.downloadFileFromByteArray = (data) => {
    var byteArray = new Uint8Array(data.ByteArray);
    var blob = new Blob([byteArray], { type: data.ContentType });
    var url = window.URL.createObjectURL(blob);
    var a = document.createElement("a");
    a.href = url;
    a.download = data.FileName;
    a.click();
    window.URL.revokeObjectURL(url);
};
window.initializeDateRangePicker = (inputId) => {
    flatpickr(inputId, {
        mode: "range", // Enables range mode
        dateFormat: "Y-m-d", // Date format (you can adjust this as needed)
    });
};

// Helper function to get the selected date range from the input field
window.getDateRange = (inputId) => {
    const input = document.getElementById(inputId);
    return input ? input.value : "";
};

window.FileUtil = {
    saveAsFile: function (fileName, base64Data) {
        const link = document.createElement('a');
        link.download = fileName;
        link.href = 'data:application/octet-stream;base64,' + base64Data;
        document.body.appendChild(link);
        link.click();
        document.body.removeChild(link);
    }
};

