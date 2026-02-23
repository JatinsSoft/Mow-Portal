window.sessionStorageOperations = {
    clearSessionStorage: function () {
        sessionStorage.clear();
    }
};

window.cookieOperations = {
    clearCookies: function () {
        var cookies = document.cookie.split("; ");
        for (var i = 0; i < cookies.length; i++) {
            var cookie = cookies[i];
            var eqPos = cookie.indexOf("=");
            var name = eqPos > -1 ? cookie.substr(0, eqPos) : cookie;
            document.cookie = name + "=;expires=Thu, 01 Jan 1970 00:00:00 GMT;path=/";
        }
    }
};

var clearBrowserHistory = function () {
    // Replace the current history state with a new one
    history.replaceState(null, document.title, location.pathname + location.search);
    // Clear forward history by pushing a new state
    history.pushState(null, document.title, location.pathname + location.search);
    history.back(); // This makes the back button "useless" since the history is the same.
}

document.addEventListener('mousedown', function (event) {
    if (event.detail > 1) {
        event.preventDefault();
        // of course, you still do not know what you prevent here...
        // You could also check event.ctrlKey/event.shiftKey/event.altKey
        // to not prevent something useful.
    }
}, false);

var viewFoldClickEvent = function () {
    // Click event handler for rows with the "view" class
    $(".fold-table tr.view td.action span.span-tooltip a.icon-open").off("click").on("click", function () {
        var $this = $(this).parent().parent().parent();
        var $nextFold = $this.next(".fold");

        // Check if the clicked row is already open
        if ($this.hasClass("open")) {
            // If open, close the clicked row and its associated fold
            $this.removeClass("open");
            $nextFold.removeClass("open");
        }
        else {
            //// If not open, close any other open rows
            //$(".fold-table tr.view.open").removeClass("open").next(".fold.open").removeClass("open");

            // Open the clicked row and its associated fold
            $this.addClass("open");
            $nextFold.addClass("open");
        }
    });
};

var toastClickEvent = function () {
    document.getElementById("toastbtn").addEventListener('click', function () {
        var toastElList = [].slice.call(document.querySelectorAll('.toast'))
        var toastList = toastElList.map(function (toastEl) {
            return new bootstrap.Toast(toastEl)
        })
        toastList.forEach(toast => toast.show())
    });
}

var invokeTogglePassword = function () {
    sessionStorage.clear();
}

var invokeToggleConfirmPassword = function () {
    document.getElementById('toggleConfirmPassword').addEventListener('click', function () {
        const passwordField = document.getElementById('confirm-password-field');
        const type = passwordField.getAttribute('type') === 'password' ? 'text' : 'password';
        passwordField.setAttribute('type', type);
        if (type === 'text') {
            document.getElementsByClassName('showConfirmPassword')[0].classList.remove('d-none');
            document.getElementsByClassName('hideConfirmPassword')[0].classList.add('d-none');
        }
        else {
            document.getElementsByClassName('hideConfirmPassword')[0].classList.remove('d-none');
            document.getElementsByClassName('showConfirmPassword')[0].classList.add('d-none');
        }
    });
}

var preventDoubleClick = function () {
    document.addEventListener('DOMContentLoaded', function () {
        document.body.addEventListener('click', function (e) {
            if (e.target.tagName === 'BUTTON') {
                e.target.disabled = true;
                // Re-enable the button after a delay if needed (optional)
                setTimeout(() => {
                    e.target.disabled = false;
                }, 2000); // Delay of 2 seconds before re-enabling
            }
        });
    });
}

var readmoreClickEvent = function () {

    $('.readmoreToggle-Btn').on('click', function () {
        const text = $(this).closest('.badge-wrap-content').find('.readFullcontent');
        if (text.hasClass('expanded')) {
            text.removeClass('expanded');
            $(this).text('Read More');
        } else {
            text.addClass('expanded');
            $(this).text('Read Less');
        }
    });
}

var clearFile = function () {
    var input = document.querySelector("#formFile");
    if (input) {
        input.value = "";
    }
}
var LoadEditor = function () {
    const rows = 10; // Number of rows visible in editor
    $('#MessageBody').summernote({
        placeholder: 'Enter Message Body',
        tabsize: 2,
        height: calculateHeight(rows)
    });

    function calculateHeight(rows) {
        const lineHeight = 24; // Approximate line height in pixels
        const padding = 16;   // Approximate padding for Summernote editor
        return rows * lineHeight + padding;
    }
}
var LoadTextEditContent = function (text) {
    $('#MessageBody').summernote("code", text);
}
var GetTextEditContent = function () {
    return $('#MessageBody').summernote("code");
}

var clearValidationMessageAndFileName = function () {
    var element = document.querySelector("#errorMessage");
    if (element) {
        element.textContent = "";
    }
    document.querySelectorAll('#fileList li').forEach(el => el.remove());     
}


window.initDateRangePicker = function (elementId, dotnetHelper) {
    $('#' + elementId).daterangepicker({
        autoUpdateInput: false,
        locale: {
            cancelLabel: 'Clear',
            format: 'MM/DD/YYYY'
        }
    });

    $('#' + elementId).on('apply.daterangepicker', function (ev, picker) {
        let range = picker.startDate.format('YYYY-MM-DD') + ' to ' + picker.endDate.format('YYYY-MM-DD');
        $(this).val(range);
        dotnetHelper.invokeMethodAsync('OnDateRangeChanged', range);
    });

    $('#' + elementId).on('cancel.daterangepicker', function () {
        $(this).val('');
        dotnetHelper.invokeMethodAsync('OnDateRangeChanged', '');
    });
};




window.generateMealInfo = () => {
    const { jsPDF } = window.jspdf;

    const doc = new jsPDF({
        orientation: "portrait",
        unit: "mm",
        format: "a4"
    });

    const element = document.getElementById('mealInfo');

    // Wait for fonts to load (especially Google Fonts)
    document.fonts.ready.then(() => {
        html2canvas(element, {
            scale: 3,       // High resolution
            useCORS: true   // Enables loading fonts/images cross-origin
        }).then(canvas => {
            const imgData = canvas.toDataURL('image/png');
            const pageWidth = doc.internal.pageSize.getWidth();
            const pageHeight = doc.internal.pageSize.getHeight();
            const imgWidth = canvas.width;
            const imgHeight = canvas.height;
            const scale = Math.min(pageWidth / imgWidth, pageHeight / imgHeight);

            const pdfWidth = imgWidth * scale;
            const pdfHeight = imgHeight * scale;

            doc.addImage(imgData, 'PNG', 0, 0, pdfWidth, pdfHeight);
            doc.save('labels_preview.pdf');
        });
    });
};


window.generateExceptionInfo = () => {
    const { jsPDF } = window.jspdf;
    const doc = new jsPDF({
        orientation: "landscape",
        unit: "mm", // Units can be "pt", "mm", "cm", or "in"
        format: "a4" // Page format
    });


    window.setDocumentTitle = function (title) {
        document.title = title;
    };

    const element = document.getElementById('exceptionInfo');
    document.fonts.ready.then(() => {
        html2canvas(element, {
            scale: 3,       // High resolution
            useCORS: true   // Enables loading fonts/images cross-origin
        }).then(canvas => {
            const imgData = canvas.toDataURL('image/png');
            const pageWidth = doc.internal.pageSize.getWidth();
            const pageHeight = doc.internal.pageSize.getHeight();
            const imgWidth = canvas.width;
            const imgHeight = canvas.height;
            const scale = Math.min(pageWidth / imgWidth, pageHeight / imgHeight);

            const pdfWidth = imgWidth * scale;
            const pdfHeight = imgHeight * scale;

            doc.addImage(imgData, 'PNG', 0, 0, pdfWidth, pdfHeight);
            doc.save('labels_preview.pdf');
        });
    });
};


    window.registerOutsideClickHandler = (elementId, dotNetHelper) => {
        const handler = (event) => {
            const element = document.getElementById(elementId);
    if (element && !element.contains(event.target)) {
        dotNetHelper.invokeMethodAsync("CloseDropdown");
            }
        };

    document.addEventListener("click", handler);

    return {
        dispose: () => {
        document.removeEventListener("click", handler);
            }
        };
    };

