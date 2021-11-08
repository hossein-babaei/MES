let selectedFileFormData = new FormData();
const uploaderIdentifier = '#pear-upload', preloadedFilesIdentifier = '#preloaded-attachments';

function uploaderInit() {
    const uploaderObj = $(uploaderIdentifier);
    if (uploaderObj.length > 0) {
        uploaderObj.append('<div class="col-auto">' +
            '<div class="pear-upload">' +
            '<div class="pear-upload-item">' +
            '<div class="row align-items-center">' +
            '<div class="col-auto">' +
            '<span class="fa fa-2x fa-upload"></span>' +
            '</div>' +
            '</div>' +
            '</div>' +
            '<input type="file" onchange="pearFileHandler(event)" multiple />' +
            '</div>' +
            '</div>');
    }
}

function pearFileHandler(e) {
    let files = e.target.files;

    if (files.length > 0) {

        $.each(files, function (i, v) {
            if (!selectedFileFormData.has(v.name)) {
                selectedFileFormData.append(v.name, v);

                let fileSize = '';
                if (v.size >= 1000000000)
                    fileSize = (v.size / 1000000000).toFixed(2) + ' GB';
                else if (v.size < 1000000000 && v.size >= 1000000)
                    fileSize = (v.size / 1000000).toFixed(2) + ' MB';
                else if (v.size < 1000000 && v.size >= 1000)
                    fileSize = (v.size / 1000).toFixed(2) + ' KB';
                else
                    fileSize = v.size + ' Byte';

                let paddingClass = 'padd-l-0';
                if (!isRtl)
                    paddingClass = 'padd-r-0';

                let extension = v.name.split('.')[v.name.split('.').length - 1];

                $(uploaderIdentifier).prepend('<div class="col-auto">' +
                    '<div class="pear-upload-item">' +
                    '<div class="pear-upload-overlay" onclick="pearUploaderRemove(this, \'' + v.name + '\')">' +
                    '<div class="d-flex align-items-center justify-content-center">' +
                    '<span class="fa fa-2x fa-times"></span>' +
                    '</div>' +
                    '</div>' +
                    '<div class="row align-items-center">' +
                    '<div class="col-auto"><img src="/img/file-icons/' + extension + '.png" width="30" /></div>' +
                    '<div class="col ' + paddingClass + '"><p class="xs m-0">' + v.name + '</p><span class="xs">' + fileSize + '</span></div>' +
                    '</div></div></div>');
            }
        });
    }

    //console.log('---------------------------------');
    //for (var pair of selectedFileFormData.entries()) {
    //    console.log(pair[0] + ', ' + pair[1]);
    //    console.log(pair[1].lastModified);
    //}
}

function pearUploaderRemove(tag, fileName) {
    if (selectedFileFormData.has(fileName))
        selectedFileFormData.delete(fileName);
    else {
        let preloaded = $(preloadedFilesIdentifier).val().split(',');
        if (preloaded.indexOf(fileName) > -1) {
            preloaded.splice(preloaded.indexOf(fileName), 1);
            $(preloadedFilesIdentifier).val(preloaded.join(','));
        }
    }

    $(tag).parents('.col-auto').remove();
}

function pearUploaderAppendFilesToFormData(formData) {
    for (var pair of selectedFileFormData.entries()) {
        let file = pair[1];
        formData.append('files[]', file);
        formData.append('fileDetails[]', file.lastModified);
    }
    return formData;
}

$(document).ready(function () {
    uploaderInit();
});