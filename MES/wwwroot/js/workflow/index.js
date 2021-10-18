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
    let tag = $(t);
    if (!$('#wf-content-container').hasClass('show'))
        $('#wf-content-container').addClass('show');
}

function backToItems() {
    $('#wf-content-container').removeClass('show');
}

function loadMoreThread(page) {
    let temp = '<div class="wf-sidebar-item" onclick="getMessageContent(this)"><div><div class="row"><div class="col-12"><span class="sender lg text-truncate">Sender name</span></div></div><div class="row"><div class="col"><span class="title text-truncate xs">Title of message</span></div><div class="col-auto"><span class="date xs">8487748</span></div></div></div><span class="fa fa-trash"></span><span class="fa fa-paperclip"></span></div>';
    $('#wf-sidebar-item-container .os-content').append(temp);
}

$(function () {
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
                    console.log(scrollInfo.ratio.y);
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
