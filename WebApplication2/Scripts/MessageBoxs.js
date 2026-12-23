(function () {
    function ensureStsDialogStyles() {
        if (document.getElementById('sts-dialog-styles')) return;
        var css = '' +
            '.sts-dlg-modal .modal-dialog { max-width: 460px; margin: 12vh auto; padding: 0 16px; }' +
            '.sts-dlg-modal .modal-content { border: none; border-radius: 14px; overflow: hidden; box-shadow: 0 20px 50px rgba(8, 40, 72, 0.24); font-family: "Inter", -apple-system, BlinkMacSystemFont, "Segoe UI", Roboto, sans-serif; }' +
            '.sts-dlg-header { background: linear-gradient(135deg, #082848 0%, #0D3B68 100%); padding: 16px 20px; display: flex; align-items: center; justify-content: space-between; gap: 12px; border-bottom: none; }' +
            '.sts-dlg-title-wrap { display: flex; align-items: center; gap: 10px; }' +
            '.sts-dlg-ico { width: 32px; height: 32px; border-radius: 9px; background: rgba(255, 255, 255, 0.14); color: #FFFFFF; display: flex; align-items: center; justify-content: center; font-size: 14px; flex-shrink: 0; }' +
            '.sts-dlg-title { margin: 0; font-size: 16px; font-weight: 700; color: #FFFFFF; letter-spacing: -0.01em; }' +
            '.sts-dlg-close { background: rgba(255, 255, 255, 0.14); border: none; width: 30px; height: 30px; border-radius: 8px; color: #FFFFFF !important; font-size: 18px; line-height: 1; opacity: 0.9; cursor: pointer; display: flex; align-items: center; justify-content: center; transition: background .15s ease; }' +
            '.sts-dlg-close:hover { background: rgba(255, 255, 255, 0.24); opacity: 1; }' +
            '.sts-dlg-body { padding: 22px 22px 18px; background: #FFFFFF; color: #1E293B; font-size: 14px; line-height: 1.55; }' +
            '.sts-dlg-body p { margin: 0; }' +
            '.sts-dlg-footer { background: #F8FAFC; border-top: 1px solid #E2E8F0; padding: 14px 20px; display: flex; align-items: center; justify-content: flex-end; gap: 10px; }' +
            '.sts-dlg-btn-cancel { height: 36px; padding: 0 16px; border-radius: 8px; border: 1px solid #CBD5E1; background: #FFFFFF; color: #475569 !important; font-size: 13px; font-weight: 600; cursor: pointer; transition: all .15s ease; }' +
            '.sts-dlg-btn-cancel:hover { background: #F1F5F9; border-color: #94A3B8; color: #0F172A !important; }' +
            '.sts-dlg-btn-ok { height: 36px; padding: 0 18px; border-radius: 8px; border: none; background: linear-gradient(135deg, #2563EB 0%, #1D4ED8 100%); color: #FFFFFF !important; font-size: 13px; font-weight: 600; cursor: pointer; box-shadow: 0 4px 12px rgba(37, 99, 235, 0.25); transition: all .15s ease; }' +
            '.sts-dlg-btn-ok:hover { background: linear-gradient(135deg, #1D4ED8 0%, #1E40AF 100%); transform: translateY(-1px); }';
        var style = document.createElement('style');
        style.id = 'sts-dialog-styles';
        style.type = 'text/css';
        style.appendChild(document.createTextNode(css));
        document.head.appendChild(style);
    }

    window.confirmDialogYesorNo = function (question, callback, pos, id) {
        confirmDialog("Confirm Action", question, "Cancel", "Yes", callback, pos, id);
    };

    window.confirmDialog = function (heading, question, cancelButtonTxt, okButtonTxt, callback, pos, id) {
        ensureStsDialogStyles();

        var confirmModal = $(
            '<div class="modal fade sts-dlg-modal" tabindex="-1" role="dialog">' +
                '<div class="modal-dialog" role="document">' +
                    '<div class="modal-content">' +
                        '<div class="sts-dlg-header">' +
                            '<div class="sts-dlg-title-wrap">' +
                                '<div class="sts-dlg-ico"><i class="fa fa-question-circle"></i></div>' +
                                '<h4 class="sts-dlg-title"></h4>' +
                            '</div>' +
                            '<button type="button" class="sts-dlg-close" data-dismiss="modal" aria-label="Close">&times;</button>' +
                        '</div>' +
                        '<div class="sts-dlg-body"><p></p></div>' +
                        '<div class="sts-dlg-footer">' +
                            '<button type="button" class="sts-dlg-btn-cancel" data-dismiss="modal"></button>' +
                            '<button type="button" id="okButton" class="sts-dlg-btn-ok"></button>' +
                        '</div>' +
                    '</div>' +
                '</div>' +
            '</div>'
        );

        confirmModal.find('.sts-dlg-title').text(heading || 'Confirm');
        confirmModal.find('.sts-dlg-body p').html(question || '');
        confirmModal.find('.sts-dlg-btn-cancel').text(cancelButtonTxt || 'Cancel');
        confirmModal.find('#okButton').text(okButtonTxt || 'Yes');

        confirmModal.find('#okButton').on('click', function () {
            if (typeof callback === 'function') {
                if (id != null) callback(id);
                else callback();
            }
            confirmModal.modal('hide');
        });

        confirmModal.on('hidden.bs.modal', function () {
            $(this).remove();
        });

        confirmModal.modal({ show: true });
    };

    window.alertDialog = function (message) {
        alertDialogDefault("Notice", message, "OK", null);
    };

    window.alertDialogDefault = function (heading, message, okButtonTxt, callback) {
        ensureStsDialogStyles();

        var alertModal = $(
            '<div class="modal fade sts-dlg-modal" tabindex="-1" role="dialog">' +
                '<div class="modal-dialog" role="document">' +
                    '<div class="modal-content">' +
                        '<div class="sts-dlg-header">' +
                            '<div class="sts-dlg-title-wrap">' +
                                '<div class="sts-dlg-ico"><i class="fa fa-info-circle"></i></div>' +
                                '<h4 class="sts-dlg-title"></h4>' +
                            '</div>' +
                            '<button type="button" class="sts-dlg-close" data-dismiss="modal" aria-label="Close">&times;</button>' +
                        '</div>' +
                        '<div class="sts-dlg-body"><p></p></div>' +
                        '<div class="sts-dlg-footer">' +
                            '<button type="button" id="okButton" class="sts-dlg-btn-ok"></button>' +
                        '</div>' +
                    '</div>' +
                '</div>' +
            '</div>'
        );

        alertModal.find('.sts-dlg-title').text(heading || 'Notice');
        alertModal.find('.sts-dlg-body p').html(message || '');
        alertModal.find('#okButton').text(okButtonTxt || 'OK');

        alertModal.find('#okButton').on('click', function () {
            if (typeof callback === 'function') {
                callback();
            }
            alertModal.modal('hide');
        });

        alertModal.on('hidden.bs.modal', function () {
            $(this).remove();
        });

        alertModal.modal({ show: true });
    };
})();
