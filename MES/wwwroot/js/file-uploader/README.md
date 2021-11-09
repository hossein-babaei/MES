# Pear Uploader
===============

## Introduction
Pear Uploader is a plugin to facilitate the upload of your files.
With this plugin, you can add or delete your desired files to the form before uploading by AJAX, without inserting a duplicate file in them.
Finally, the files and the date of the last modified date file separately In FormData.

## Usage
To use the plugin, just add the style sheet file after bootstrap at the top of the page and the script file after jQuery to your page.
Finally using a tag with the following form:

```html
<div class="row" id="pear-upload"></div>
```

Upon loading the page, this tag is automatically detected and finally your uploader is ready.

If you want to work in a modal or other position after loading the uploader page, you must use the "uploaderInit();" method Call in your code.

To add selected files to FormData, use the "pearUploaderAppendFilesToFormData([your form data as input]);" method as follows:
let formData = new FormData();
formData = pearUploaderAppendFilesToFormData(formData);