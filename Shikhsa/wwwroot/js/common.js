function ShowSuccess(message) {

   Swal.fire({
       icon: 'success',
       title: 'Success',
       text: message,
       confirmButtonColor: '#198754'
   });

}

function ShowError(message) {

   Swal.fire({
       icon: 'error',
       title: 'Error',
       text: message,
       confirmButtonColor: '#dc3545'
   });

}

function ShowWarning(message) {

   Swal.fire({
       icon: 'warning',
       title: 'Warning',
       text: message,
       confirmButtonColor: '#ffc107'
   });

}

function ShowInfo(message) {

   Swal.fire({
       icon: 'info',
       title: 'Information',
       text: message
   });

}
// ================== CONFIRM POPUP (SweetAlert2) ==================
function ShowConfirm(message, onConfirm, options) {
    options = options || {};

    Swal.fire({
        icon: options.icon || 'warning',
        title: options.title || (window.TXT?.areYouSure || 'Are you sure?'),
        text: message || '',
        showCancelButton: true,
        confirmButtonColor: options.confirmColor || '#dc3545',
        cancelButtonColor: '#6c757d',
        confirmButtonText: options.confirmText || (window.TXT?.yesDelete || 'Yes, delete'),
        cancelButtonText: options.cancelText || (window.TXT?.cancel || 'Cancel'),
        reverseButtons: true,
        focusCancel: true
    }).then(function (result) {
        if (result.isConfirmed && typeof onConfirm === 'function') {
            onConfirm();
        }
    });
}

// ================== data-confirm HANDLER ==================
// Use on <a>, <button>:  data-confirm="message"
// Optional: data-confirm-text="Yes, activate"  data-confirm-color="#198754"  data-confirm-icon="question"
$(document).on('click', '[data-confirm]', function (e) {
    e.preventDefault();
    var el = this;

    ShowConfirm(el.getAttribute('data-confirm'), function () {
        if (el.tagName === 'A') {
            window.location.href = el.href;
        } else if (el.form) {
            el.form.submit();
        }
    }, {
        confirmText: el.getAttribute('data-confirm-text') || undefined,
        confirmColor: el.getAttribute('data-confirm-color') || undefined,
        icon: el.getAttribute('data-confirm-icon') || undefined
    });
});
// async function ConfirmDelete(message) {

//    const result = await Swal.fire({
//        title: 'Are you sure?',
//        text: message,
//        icon: 'warning',
//        showCancelButton: true,
//        confirmButtonColor: '#dc3545',
//        cancelButtonColor: '#6c757d',
//        confirmButtonText: 'Yes',
//        cancelButtonText: 'No'
//    });

//    return result.isConfirmed;
// }
// toastr.options = {
//     closeButton: true,
//     progressBar: true,
//     newestOnTop: true,
//     preventDuplicates: true,
//     positionClass: "toast-top-right",
//     timeOut: 3000,
//     extendedTimeOut: 1000
// };

// function ShowSuccess(message) {
//     toastr.success(message);
// }

// function ShowError(message) {
//     toastr.error(message);
// }

// function ShowWarning(message) {
//     toastr.warning(message);
// }

// function ShowInfo(message) {
//     toastr.info(message);
// }