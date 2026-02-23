// Multiselect
var DOMContentLoadedEvent = function () {
    setCheckboxSelectLabels();

    document.querySelectorAll('.toggle-next').forEach(function (element) {
        element.addEventListener('click', function (event) {
            const nextElement = this.nextElementSibling;
            if (nextElement && nextElement.classList.contains('checkboxes')) {
                nextElement.style.display = (nextElement.style.display === 'none' || nextElement.style.display === '') ? 'block' : 'none';
            }
            event.preventDefault();
            event.stopPropagation(); // Stop the click event from bubbling up
        });
    });

    document.querySelectorAll('.ckkBox').forEach(function (element) {
        element.addEventListener('change', function (event) {
            toggleCheckedAll(this);
            setCheckboxSelectLabels();
            event.preventDefault();
            event.stopPropagation(); // Stop the click event from bubbling up
        });
    });
};

var getHfValue = function () {
    return document.getElementById("HfValue").value;
}

function setCheckboxSelectLabels() {
    document.querySelectorAll('.wrapper').forEach(function (wrapper) {
        var HfValue = document.getElementById('HfValue');
        HfValue.value = '';//MANUAL RESET - NEED TO FIND BETTER WAY
        const checkboxes = wrapper.querySelectorAll('.ckkBox');
        const label = wrapper.querySelector('.checkboxes') ? wrapper.querySelector('.checkboxes').id : '';
        const button = wrapper.querySelector('button');
        let prevText = '';
        let IsAnySelected = false;

        checkboxes.forEach(function (checkbox) {
            if (checkbox.checked) {
                const rId = checkbox.getAttribute('data-id');
                const text = checkbox.nextElementSibling ? checkbox.nextElementSibling.innerHTML : '';
                let btnText = prevText + text;
                const numberOfChecked = wrapper.querySelectorAll('input.val:checked').length;

                if (numberOfChecked >= 3) {
                    btnText = numberOfChecked + ' ' + label + ' selected';
                }

                if (button) {
                    button.textContent = btnText;
                }

                prevText = btnText + ', ';
                if (HfValue.value !== undefined && HfValue.value !== '' && HfValue.value !== ',') {
                    HfValue.value = HfValue.value + ',' + rId;
                }
                else if (HfValue.value === undefined || HfValue.value === '') {
                    HfValue.value = rId;
                }
                IsAnySelected = true;
            }
        });

        if (!IsAnySelected) {
            if (button) {
                button.textContent = 'Select';
            }
        }
    });
}

function toggleCheckedAll(checkbox) {
    const apply = checkbox.closest('.wrapper').querySelector('.apply-selection');
    if (apply) {
        apply.style.display = 'block';
    }
    let val = checkbox.closest('.checkboxes').querySelectorAll('.val');
    let all = checkbox.closest('.checkboxes').querySelectorAll('.all');
    let allValChecked = [...val].every(el => el.checked);

    if (checkbox.classList.contains('all')) {
        var IsAllSelected = all[0].checked;
        val.forEach(function (el) {
            el.checked = IsAllSelected;
        });
    } else {
        all.forEach(function (el) {
            el.checked = false;
        });
    }

    allValChecked = [...val].every(el => el.checked);
    if (allValChecked) {
        all.forEach(function (el) {
            el.checked = true;
        });
    }
}