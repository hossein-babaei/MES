let fetchType = $('#wf-sidebar-item-container').data('type'), userId = $('#wf-siebar').data('user-id'), isDoneStatus = false;

function pageZoom(op) {
    let step = 10, max = 200, min = 50, currentValue = parseInt($('#wf-footer-tools #zoom-val').val());
    if (op == '+') {
        let nextValue = currentValue + step;
        if (nextValue <= max) {
            $('#wf-content .zoomable').css({
                'zoom': nextValue / 100,
                '-moz-transform': nextValue / 100,
                '-moz-transform-origin': '0 0'
            });
            $('#zoom-val').val(nextValue);
            $('#zoom-label').text(nextValue);
        }
    } else {
        let nextValue = currentValue - step;
        if (nextValue >= min) {
            $('#wf-content .zoomable').css({
                'zoom': nextValue / 100,
                '-moz-transform': nextValue / 100,
                '-moz-transform-origin': '0 0'
            });
            $('#zoom-val').val(nextValue);
            $('#zoom-label').text(nextValue);
        }
    }
}

function getMessageContent(t) {
    let tag = $(t),
        type = 'Workflow';

    if (tag.data('type') == -1)
        type = 'Mail';

    if (!tag.hasClass('loaded')) {
        $.ajax({
            type: 'POST',
            url: '/Workflow/GetMessageContent',
            data: { 'rowId': tag.data('row-id'), 'isUnread': tag.hasClass('unread'), 'type': type },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-content').html(r);
                $('#wf-footer-tools .total-count').text($('#wf-total-item-count-input').val());
                $('#wf-footer-tools .unread-count').text($('#workflow-message-quantity .badge-success').text());

                $('.wf-sidebar-item').removeClass('loaded');
                tag.addClass('loaded');

                if ($('#wf-main-menu a.active').data('category') == 'Inbox') {
                    if (tag.hasClass('unread'))
                        tag.removeClass('unread');
                }

                if (fetchType == 'search') {
                    let keyword = $('#wf-sidebar-search-form input[name=keyword]').val();
                    if ($.trim(keyword) != '') {
                        $('#wf-content .title').mark(keyword);
                        $('#wf-content .zoomable').mark(keyword);
                    }
                }
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });

        if (!$('#wf-content-container').hasClass('show'))
            $('#wf-content-container').addClass('show');
    }
}

function deleteMessage(t) {
    let parent = $(t).parents('.wf-sidebar-item');
    $.ajax({
        type: 'DELETE',
        url: '/Workflow/DeleteWorkflowMessage',
        data: { 'rowId': parent.data('row-id') },
        dataType: 'json',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            notify(r.Message, r.Status);
            if (r.Status == 'success') {
                if (parent.hasClass('loaded'))
                    $('#wf-content').html('');
                parent.fadeOut(200);
                setTimeout(function () {
                    parent.remove();
                }, 201);

                $('#wf-total-item-count-input').val(parseInt($('#wf-total-item-count-input').val() - 1));
            }
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function backToItems() {
    $('#wf-content-container').removeClass('show');
}

function loadMoreThread(page) {

    let totalItemCount = $('#wf-total-item-count-input').val(),
        totalItemLoaded = $('#wf-sidebar-item-container .wf-sidebar-item').length,
        ajaxUrl = '/Workflow/Index',
        data = { 'pageNumber': 1, 'requestType': $('#wf-main-menu a.active').data('type'), 'categoryRowId': $('#wf-main-menu a.active').data('category'), 'status': $('.wf-sidebar-tab.active').data('status') };

    if (fetchType == 'search') {
        ajaxUrl = '/Workflow/SidebarSearch';
        data = { 'pageNumber': 1, 'requestType': $('#wf-main-menu a.active').data('type'), 'categoryRowId': $('#wf-main-menu a.active').data('category'), 'status': $('.wf-sidebar-tab.active').data('status'), 'searchCategory': $('#wf-sidebar-search-form select[name=category]').val(), 'keyword': $('#wf-sidebar-search-form input[name=keyword]').val() };
    }

    if (totalItemCount > totalItemLoaded)
        $.ajax({
            type: 'POST',
            url: ajaxUrl,
            data: data,
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-sidebar-item-container .os-content').append(r);
                $('#wf-sidebar-item-container').data('page', parseInt(page) + 1);

                //$('#wf-sidebar-item-container').data('total-item-count', $('#wf-total-item-count-input').val());
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });

}

function sidebarSearch() {
    let keyword = $('#wf-sidebar-search-form input[name=keyword]').val();

    if ($.trim(keyword) == '' && fetchType == 'search') {
        let firstFolder = $($('#wf-main-menu li')[0]).find('a'),
            firstTab = $($('.wf-sidebar-tab')[0]);

        $.ajax({
            type: 'POST',
            url: '/Workflow/Index',
            data: { 'pageNumber': 1, 'requestType': firstFolder.data('type'), 'categoryRowId': firstFolder.data('category'), 'status': firstTab.data('status') },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-sidebar-item-container .os-content').html(r);
                $('#wf-sidebar-item-container').data('page', 1);
                //$('#wf-sidebar-item-container').data('total-item-count', $('#wf-total-item-count-input').val());
                $('#wf-sidebar-item-container').data('type', 'normal');
                fetchType = 'normal';

                $('#wf-main-menu a').removeClass('active');
                $('.wf-sidebar-tab').removeClass('active');

                firstFolder.addClass('active');
                firstTab.addClass('active');

                $('#wf-content').html('');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });

    } else if ($.trim(keyword) == '' && fetchType == 'normal') {
        return false;
    } else {
        if (fetchType == 'normal')
            $('#wf-sidebar-item-container').data('page', 1);

        $.ajax({
            type: 'POST',
            url: '/Workflow/SidebarSearch',
            data:
            {
                'pageNumber': $('#wf-sidebar-item-container').data('page'),
                'requestType': $('#wf-main-menu a.active').data('type'),
                'categoryRowId': $('#wf-main-menu a.active').data('category'),
                'status': $('.wf-sidebar-tab.active').data('status'),
                'searchCategory': $('#wf-sidebar-search-form select[name=category]').val(),
                'keyword': keyword
            },
            dataType: 'html',
            beforeSend: function () {
                preloader();
            },
            success: function (r) {
                $('#wf-sidebar-item-container .os-content').html(r);
                $('#wf-sidebar-item-container').data('page', 1);
                //$('#wf-sidebar-item-container').data('total-item-count', $('#wf-total-item-count-input').val());
                $('#wf-sidebar-item-container').data('type', 'search');
                fetchType = 'search';

                $('#wf-sidebar .title').mark(keyword);
                $('#wf-content').html('');
            },
            error: function (e) {
                notify(e.responseText, 'error');
            },
            complete: function () {
                preloader();
            }
        });
    }
}

function showWorkflowSteps(rowId) {
    $.ajax({
        type: 'POST',
        url: '/Workflow/WorkflowStepDiagram',
        data: { 'messageRowId': rowId },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#modal-section').html(r);

            //var newline = String.fromCharCode(13, 10);
            //var x = $('#modal-section .mermaid').text();.replaceAll('\\n', newline);

            //console.log(x);

            mermaid.render('preparedScheme', $('#modal-section .mermaid').text(), function myfunction(x) {
                $('#modal-section .mermaid').html(x);
            });

            $('#step-modal').css('z-index', '1201');
            $('#step-modal').modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

$('#wf-main-menu a').click(function () {
    let clickedItem = $(this);

    if (clickedItem.hasClass('active'))
        return false;

    if (clickedItem.data('category') == "SentMails") {
        $('#wf-sidebar-tabs').fadeOut(100);
        $('#wf-sidebar-tabs').next().fadeOut(100);
    } else {
        $('#wf-sidebar-tabs').fadeIn(100);
        $('#wf-sidebar-tabs').next().fadeIn(100);
    }

    let type = $('#wf-sidebar-item-container').data('type'),
        ajaxUrl = '/Workflow/Index',
        data = { 'pageNumber': 1, 'requestType': clickedItem.data('type'), 'categoryRowId': clickedItem.data('category'), 'status': $('.wf-sidebar-tab.active').data('status') };

    if (type == 'search') {
        ajaxUrl = '/Workflow/SidebarSearch';
        data = { 'pageNumber': 1, 'requestType': clickedItem.data('type'), 'categoryRowId': clickedItem.data('category'), 'status': $('.wf-sidebar-tab.active').data('status'), 'searchCategory': $('#wf-sidebar-search-form select[name=category]').val(), 'keyword': $('#wf-sidebar-search-form input[name=keyword]').val() };
    }

    $.ajax({
        type: 'POST',
        url: ajaxUrl,
        data: data,
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#wf-sidebar-item-container .os-content').html(r);
            $('#wf-sidebar-item-container').data('page', 1);
            //$('#wf-sidebar-item-container').data('total-item-count', $('#wf-total-item-count-input').val());
            $('#wf-main-menu a').removeClass('active');
            clickedItem.addClass('active');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
});

$('.wf-sidebar-tab').click(function () {
    let clickedItem = $(this);

    if (clickedItem.hasClass('active'))
        return false;

    let ajaxUrl = '/Workflow/Index',
        data = { 'pageNumber': 1, 'requestType': $('#wf-main-menu a.active').data('type'), 'categoryRowId': $('#wf-main-menu a.active').data('category'), 'status': clickedItem.data('status') };

    if (fetchType == 'search') {
        ajaxUrl = '/Workflow/SidebarSearch';
        data = { 'pageNumber': 1, 'requestType': $('#wf-main-menu a.active').data('type'), 'categoryRowId': $('#wf-main-menu a.active').data('category'), 'status': clickedItem.data('status'), 'searchCategory': $('#wf-sidebar-search-form select[name=category]').val(), 'keyword': $('#wf-sidebar-search-form input[name=keyword]').val() };
    }

    $.ajax({
        type: 'POST',
        url: ajaxUrl,
        data: data,
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#wf-sidebar-item-container .os-content').html(r);
            $('#wf-sidebar-item-container').data('page', 1);
            //$('#wf-sidebar-item-container').data('total-item-count', $('#wf-total-item-count-input').val());
            $('.wf-sidebar-tab').removeClass('active');
            clickedItem.addClass('active');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
});

$('#wf-sidebar-search-form').on('submit', function (e) {
    e.preventDefault();
    sidebarSearch();
});

$('#is-done-switch').change(function () {
    if ($(this).is(":checked"))
        isDoneStatus = true;
    else
        isDoneStatus = false;
});

function wfReply(rowId) {
    $.ajax({
        type: 'GET',
        url: '/Workflow/Reply',
        data: { 'rowId': rowId },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#modal-section').html(r);
            uploaderInit();

            if (isRtl)
                CKEDITOR.replace('reply-content', {
                    customConfig: '/lib/ckeditor/config.js'
                });
            else
                CKEDITOR.replace('reply-content', {
                    customConfig: '/lib/ckeditor/config-ltr.js'
                });

            $('#reply-modal').modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function saveWfReply() {
    let replyModal = $('#reply-modal'),
        userInput = CKEDITOR.instances['reply-content'].getData();

    if (userInput != '') {

        let subject = replyModal.find('#subject').val(),
            rowId = replyModal.find('#row-id').val(),
            receiverId = replyModal.find('#sender-id').val(),
            formData = new FormData();

        formData = pearUploaderAppendFilesToFormData(formData);
        formData.append('rowId', rowId);
        formData.append('subject', subject);
        formData.append('receiverId', receiverId);
        formData.append('messageContent', userInput);

        preloader();

        ajax = new XMLHttpRequest();
        //ajax.upload.addEventListener("progress", progressHandler, false);
        ajax.addEventListener("load", completeHandler, false);
        ajax.addEventListener("error", transferFailed);
        ajax.open("POST", "/Workflow/Reply");
        ajax.send(formData);

        function completeHandler(e) {
            let response = JSON.parse(e.currentTarget.response);

            $('#reply-modal').modal('hide');
            showNotificationModal(response);

            setTimeout(function () {
                preloader();
            }, 1000);
        }
        function transferFailed() {
            notify('An error occurred while transferring the file.', 'error');
            setTimeout(function () {
                preloader();
            }, 1000);
        }
    }
}

function wfForward(rowId) {
    $.ajax({
        type: 'GET',
        url: '/Workflow/Forward',
        data: { 'rowId': rowId },
        dataType: 'html',
        beforeSend: function () {
            preloader();
        },
        success: function (r) {
            $('#modal-section').html(r);
            uploaderInit();

            $('.select2-multiple').select2(
                {
                    width: '100%',
                    theme: 'bootstrap',
                    dropdownParent: $('#forward-modal')
                }
            );

            if (isRtl)
                CKEDITOR.replace('forward-content', {
                    customConfig: '/lib/ckeditor/config.js'
                });
            else
                CKEDITOR.replace('forward-content', {
                    customConfig: '/lib/ckeditor/config-ltr.js'
                });

            $('#forward-modal').modal('show');
        },
        error: function (e) {
            notify(e.responseText, 'error');
        },
        complete: function () {
            preloader();
        }
    });
}

function saveWfForward() {
    let forwardModal = $('#forward-modal'),
        receivers = $('#receivers').val(),
        userInput = CKEDITOR.instances['forward-content'].getData();

    if (receivers.length > 0) {
        if (userInput != '') {

            let subject = forwardModal.find('#subject').val(),
                rowId = forwardModal.find('#row-id').val(),
                preloadedAttachments = forwardModal.find('#preloaded-attachments').val(),
                formData = new FormData();

            formData = pearUploaderAppendFilesToFormData(formData);
            formData.append('rowId', rowId);
            formData.append('subject', subject);
            formData.append('receivers', receivers);
            formData.append('messageContent', userInput);
            formData.append('preloadedAttachments', preloadedAttachments);

            preloader();

            ajax = new XMLHttpRequest();
            //ajax.upload.addEventListener("progress", progressHandler, false);
            ajax.addEventListener("load", completeHandler, false);
            ajax.addEventListener("error", transferFailed);
            ajax.open("POST", "/Workflow/Forward");
            ajax.send(formData);

            function completeHandler(e) {
                let response = JSON.parse(e.currentTarget.response);

                forwardModal.modal('hide');
                showNotificationModal(response);

                setTimeout(function () {
                    preloader();
                }, 1000);
            }
            function transferFailed() {
                notify('An error occurred while transferring the file.', 'error');
                setTimeout(function () {
                    preloader();
                }, 1000);
            }
        }
    } else {
        $('#receivers').focus();
        $('#receivers').select2('open');
    }
}

$(document).on('mouseenter', '.wf-sidebar-item', function () {
    let related = $(this).data('related'),
        category = $('#wf-main-menu a.active').data('category');

    if (category != 'Sent' && related == '')
        $(this).find('.fa-trash').css('display', 'block');
});

$(document).on('mouseleave', '.wf-sidebar-item', function () {
    $(this).find('.fa-trash').css('display', 'none');
});

$(function () {
    //reseting sidebar search input tag onload
    $('#wf-sidebar-search').val('');

    $('#wf-main-menu').overlayScrollbars(
        {
            overflowBehavior: {
                x: "scroll",
                y: "none"
            }
        });
    $('#wf-sidebar-item-container').overlayScrollbars(
        {
            overflowBehavior: {
                x: "none",
                y: "scroll"
            },
            scrollbars: {
                autoHide: "scroll",
                autoHideDelay: 800
            },
            callbacks: {
                onScroll: function () {
                    var scrollInfo = this.scroll();
                    if (scrollInfo.ratio.y === 1)
                        loadMoreThread($('#wf-sidebar-item-container').data('page'));
                }
            }
        });
    $('#wf-content').overlayScrollbars(
        {
            overflowBehavior: {
                x: "none",
                y: "scroll"
            },
            scrollbars: {
                autoHide: "scroll",
                autoHideDelay: 800
            }
        });

});

//mermaid.initialize({
//    theme: 'forest',
//    // themeCSS: '.node rect { fill: red; }',
//    logLevel: 3,
//    securityLevel: 'loose',
//    flowchart: { curve: 'basis' },
//    gantt: { axisFormat: '%m/%d/%Y' },
//    sequence: { actorMargin: 50 },
//    // sequenceDiagram: { actorMargin: 300 } // deprecated
//});

