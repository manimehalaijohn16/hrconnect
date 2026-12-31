/* ==========================================================================
   HR Connect — Global Client-Side Validation & Unobtrusive Re-Parse Helper
   ========================================================================== */
(function (window, $) {
    'use strict';
    if (!$) return;

    function initFormsInContainer(container) {
        var $scope = container ? $(container) : $(document);
        if ($.validator && $.validator.unobtrusive) {
            $scope.find('form').each(function () {
                var $f = $(this);
                $f.removeData('validator').removeData('unobtrusiveValidation');
                $.validator.unobtrusive.parse($f);
            });
        }
    }

    // Clear invalid styling as soon as user corrects a field
    $(document).on('input change', '.input-validation-error, .sts-input-invalid', function () {
        var $el = $(this);
        if ($.trim($el.val() || '') !== '') {
            $el.removeClass('sts-input-invalid');
        }
    });

    // Global file input extension & max-size validation
    $(document).on('change', 'input[type="file"][data-sts-ext], input[type="file"][data-sts-maxmb]', function () {
        var input = this;
        var $input = $(input);
        var extAttr = ($input.attr('data-sts-ext') || '').toLowerCase();
        var maxMb = parseFloat($input.attr('data-sts-maxmb') || '0');
        var allowed = extAttr ? extAttr.split(',').map(function (s) { return $.trim(s); }).filter(Boolean) : [];
        var errMsg = '';

        if (input.files && input.files.length > 0) {
            for (var i = 0; i < input.files.length; i++) {
                var f = input.files[i];
                if (f.size <= 0) {
                    errMsg = 'Selected file "' + f.name + '" is empty.';
                    break;
                }
                if (maxMb > 0 && f.size > maxMb * 1024 * 1024) {
                    errMsg = 'File "' + f.name + '" exceeds the ' + maxMb + ' MB limit.';
                    break;
                }
                if (allowed.length > 0) {
                    var idx = f.name.lastIndexOf('.');
                    var ext = idx >= 0 ? f.name.substring(idx).toLowerCase() : '';
                    if (allowed.indexOf(ext) === -1) {
                        errMsg = 'Invalid file type "' + ext + '". Allowed: ' + allowed.join(', ');
                        break;
                    }
                }
            }
        }

        var $msgTarget = $input.siblings('.sts-file-val-msg');
        if ($msgTarget.length === 0) {
            $msgTarget = $('<span class="field-validation-error sts-file-val-msg" style="display:block;margin-top:4px;"></span>');
            $input.after($msgTarget);
        }

        if (errMsg) {
            $msgTarget.text(errMsg).show();
            $input.addClass('sts-input-invalid').val('');
        } else {
            $msgTarget.text('').hide();
            $input.removeClass('sts-input-invalid');
        }
    });

    // Reject whitespace-only required inputs on standard form submit
    $(document).on('submit', 'form', function (e) {
        var $form = $(this);
        var hasBlank = false;
        $form.find('input[required], textarea[required], select[required], [data-val-required]').each(function () {
            var $el = $(this);
            if ($el.is(':disabled') || $el.is(':hidden') || $el.attr('type') === 'hidden') return;
            var val = $el.val();
            if (typeof val === 'string' && val.length > 0 && $.trim(val) === '') {
                $el.addClass('sts-input-invalid');
                hasBlank = true;
            }
        });
        if (hasBlank) {
            e.preventDefault();
            return false;
        }
    });

    // Automatically re-parse unobtrusive validation after jQuery AJAX loads into #page-wrapper or modals
    $(document).ajaxComplete(function (_evt, _xhr, settings) {
        if (settings && settings.type && settings.type.toUpperCase() === 'GET') {
            setTimeout(function () {
                initFormsInContainer('#page-wrapper');
                initFormsInContainer('.modal.in, .modal.show');
            }, 60);
        }
    });

    window.stsInitValidation = initFormsInContainer;
})(window, window.jQuery);
