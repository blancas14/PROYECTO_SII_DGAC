$(document).ready(function () {
    $('body').on("click", ".modalMTC", function () {

        var url = $(this).attr('data-url');

        if (url == null || $.trim(url).length == 0)
            return bootbox.alert("No tiene seleccionado ninguna opcion");

        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal";
        var seccionContenedor = ".contenedor";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
                bloquoteModal();
            },
            success: function (data) {
                desbloqObject();
                desbloqModal();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });


    });

    $('body').on("click", ".modalMTC2", function () {
        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
                bloquoteModal();
            },
            success: function (data) {
                desbloqObject();
                desbloqModal();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });
    });

    $('body').on("click", ".modalMTC3", function () {
        var url = $(this).attr('data-url');
        var divModal = $(this).attr('data-div');
        var divContenedor = $(this).attr('data-contenedor');

        var seccionModal = ".seccionModal3";
        var seccionContenedor = ".contenedor3";

        if (divModal) {
            seccionModal = "#" + divModal;
        }

        if (divContenedor) {
            seccionContenedor = "#" + divContenedor;
        }

        $.ajax({
            url: url,
            beforeSend: function () {
                bloquoteObject();
                bloquoteModal();
            },
            success: function (data) {
                desbloqObject();
                desbloqModal();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            }
        });
    });

    $('body').on("click", ".closeModalId", function () {
        var modal = $(this).attr('modal-data-id');
        $(modal).modal('hide');
    });
    

    $(document.body).on('keypress', 'input[type=text]', function (e) {
        if (permite(e, $(this).attr('data-valid'))) {
            return true;
        }
        e.preventDefault();
        return false;
    });

    $("input[type=search]").keypress(function (e) {
        if (permite(e, $(this).attr('data-valid'))) {
            return true;
        }
        e.preventDefault();
        return false;
    });
    $("textarea").keypress(function (e) {
        if (permite(e, $(this).attr('data-valid'))) {
            return true;
        }
        e.preventDefault();
        return false;
    });

    $(".fechaslash").keyup(function (e) {
        var val = $(this).val();
        if (e.which >= 48) {
            if (val.length == 2 || val.length == 5) {               
                var val = val + "/";
                $(".fechaslash").val(val);
            }
        }
    });

    $('body').on("click", ".k-combobox .erasetext", function () {
        try {
            var ariaowns = $(this).attr("aria-owns");
            //console.log(ariaowns);
        
            var idx = ariaowns.split("_listbox");
        
            //console.log(idx[0]);
        
            $("#" + idx[0]).data("kendoComboBox").value("");
            $("#" + idx[0]).data("kendoComboBox").text("");
        }
        catch(e){

        }
    });
    
    $('body').on("click", ".close-alert", function () {
        var alert_id = $(this).closest('div').attr('id');
        $("#" + alert_id).hide();
    });

    bootbox.setDefaults({
        locale: "es"
    });
});

$(document).on('show.bs.modal', '.modal', function (event) {
    var zIndex = 1040 + (10 * $('.modal:visible').length);
    $(this).css('z-index', zIndex);
    setTimeout(function () {
        $('.modal-backdrop').not('.modal-stack').css('z-index', zIndex - 1).addClass('modal-stack');
    }, 0);
});

$(document).ajaxError(function (event, request, settings) {

    var notification = $("#notification").kendoNotification({
        position: {
            pinned: true,
            top: 30,
            right: 30
        },
        autoHideAfter: 0,
        stacking: "down",
        templates: [{
            type: "info",
            template: $("#emailTemplate").html()
        }, {
            type: "error",
            template: $("#errorTemplate").html()
        }, {
            type: "upload-success",
            template: $("#successTemplate").html()
        }]

    }).data("kendoNotification");
    
    notification.show({
        //title: "Error de Conexion",
        title: "SU SESIÓN EXPIRO",
        message: "Inicie Sesión Nuevamente"
    }, "error");
});
function modalAjaxReporte(url, Data) {
    seccionModal = ".seccionModalReporte";
    seccionContenedor = ".contenedorReporte";

    $.ajax({
        url: url,
        data: Data,
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            desbloqObject();
            desbloqModal();
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log(xhr.status);
            console.log(xhr.responseText);
            console.log(thrownError);
            desbloqObject();
            desbloqModal();
        }
    });
}
function modalAjaxRequestGet(url, divModal, divContenedor, Data) {
    var seccionModal = ".seccionModal";
    var seccionContenedor = ".contenedor";

    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;

    seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;

    url = (Data) ? (($.trim(Data).length > 0) ? url + "?" + $.trim(Data) : "") : url;
    
    $.ajax({
        url: url,
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            $('body').removeClass('modal-open');
            $('body').css('padding-right', '');
            desbloqObject();
            desbloqModal();
            
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log(xhr.status);
            console.log(xhr.responseText);
            console.log(thrownError);
        }
    });
}
function modalAjaxRequestGet2(url, divModal, divContenedor, Data) {
    var seccionModal = ".seccionModal2";
    var seccionContenedor = ".contenedor2";

    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;

    seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;

    url = (Data) ? (($.trim(Data).length > 0) ? url + "?" + $.trim(Data) : "") : url;

    $.ajax({
        url: url,
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
            desbloqObject();
            desbloqModal();
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log(xhr.status);
            console.log(xhr.responseText);
            console.log(thrownError);
        }
    });
}
function modalAjaxRequestGet3(url, divModal, divContenedor, Data) {
    var seccionModal = ".seccionModal3";
    var seccionContenedor = ".contenedor3";

    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;

    seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;

    url = (Data) ? (($.trim(Data).length > 0) ? url + "?" + $.trim(Data) : "") : url;

    $.ajax({
        url: url,
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {
            desbloqObject();
            desbloqModal();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });
}
function prepareReport(divID, nomReporte, detParam) {
    $.ajax({
        url: '/Reportes/postReportParam',
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({ detParam: detParam }),
        beforeSend: function () {
            bloquoteObject('');
        },
        success: function (response) {
            var DataObject = response.Object;
            if (DataObject.flag) {
                ViewReport(divID, nomReporte);
            }
            else {
                $("#" + divID).html('');
                $("#" + divID).html('<strong><h3>' + DataObject.message + '</h3></strong>');
            }
            desbloqObject('');
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject('');
        console.log("Request Failed: " + err);
        $("#" + divID).html('');
        $("#" + divID).html('<strong><h3>Request Failed: ' + err + '</h3></strong>');
    });
}
function modalClose(divModal) {
    var seccionModal = "#contenedor";
    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;
    $(seccionModal).modal('hide');
}
function modalClose2(divModal) {
    var seccionModal = "#contenedor2";
    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;
    $(seccionModal).modal('hide');
}
function actionRequestGet(url, Data) {
    url = (Data) ? ($.trim(Data).length > 0) ? url + "?" + $.trim(Data) : "" : url;
    window.location = url;
}
function activaTab(id, tab) {
    $('#' + id + ' a[href="#' + tab + '"]').tab('show');
}
function errorAddMessage(divError, listaError, errorData) {    
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();

    if (errorData != null)
    {
        $("#" + divError).removeClass("valError").addClass("valError");
        $("#" + listaError).append("<li>" + errorData + "</li>");        
    }
    
}
function errorAddModelo(divError, listaError, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $("#" + listaError).append("<li>" + value + "</li>");
            }
            else {
                $("#" + key).removeClass("valError").addClass("valError");
                $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });
}

function errorAddModeloHtml(divError, listaError, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $(".valError").removeClass("valError");
    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $("#" + listaError).append("<li>" + value + "</li>");
            }
            else {
                $("#" + key).removeClass("valError").addClass("valError");
                $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });
}

function errorAddJS(divError, listaError, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $.each(errorData, function (key, value) {
        $.each(value, function (key, value) {
            if (value != null) {
                if (key == "*") {
                    $("#" + listaError).append("<li>" + value + "</li>");
                }
                else {
                    $("#" + key).removeClass("valError").addClass("valError");
                    $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
                }
            }
        });
    });
}
function errorAddJSHtml(divError, listaError, errorData) {
    $("#" + divError).removeAttr("style");
    $("#" + listaError).empty();
    $(".valError").removeClass("valError");
    $.each(errorData, function (key, value) {
        $.each(value, function (key, value) {
            if (value != null) {
                if (key == "*") {
                    $("#" + listaError).append("<li>" + value + "</li>");
                }
                else {
                    $("#" + key).removeClass("valError").addClass("valError");
                    $("#" + listaError).append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
                }
            }
        });
    });
}
function errorObject(key) {
    $("#" + key).removeClass("valError").addClass("valError");
}
function addAlert(message) {
    var popupNotification = $("#popupNotification").kendoNotification({
        position: {
            pinned: true,
            top: 30,
            right: 30
        },
        autoHideAfter: 2000,
        stacking: "down",
        templates: [{
            type: "error",
            template: "<div class='wrong-pass'><img src='../Content/images/error-icon.png' /><h3>#: titulo #</h3><p> #: mensage # </p></div>"
        }, {
            type: "upload-success",
            template: "<div class='wrong-pass'><img src='../Content/images/success-icon.png' /><h3>#: titulo #</h3><p> #: mensage # </p></div>"
        }]
    });
    popupNotification.data("kendoNotification").show({ titulo: "error", mensage: message }, "error");
}
function addMessage(message) {
    var popupNotification = $("#popupNotification").kendoNotification({
        position: {
            pinned: true,
            top: 30,
            right: 30
        },
        autoHideAfter: 2000,
        stacking: "down",
        templates: [{
            type: "error",
            template: "<div class='wrong-pass'><img src='../Content/images/error-icon.png' /><h3>#: titulo #</h3><p> #: mensage # </p></div>"
        }, {
            type: "upload-success",
            template: "<div class='wrong-pass'><img src='../Content/images/success-icon.png' /><h3>#: titulo #</h3><p> #: mensage # </p></div>"
        }]
    });
    popupNotification.data("kendoNotification").show({ titulo: "error", mensage: message }, "upload-success");
}

function addKendoMessage(type,template,title,message) {
    
    var notification = $("#popupNotification").kendoNotification({
        position: {
            pinned: true,
            top: 30,
            right: 30
        },
        autoHideAfter: 3000,
        stacking: "down",
        templates: [{
            type: type,
            template: $("#" + template).html()
        }]

    }).data("kendoNotification");

    notification.show({
        title: title,
        message: message
    }, type);
}


function disableDiv(id) {
    $("#" + id).find('input, button, textarea, select, table,tr ,td, th, a').prop("disabled", true);
}
function enabledDiv(id) {
    $("#" + id).find('input, button, textarea, select, table,tr ,td, th, a').prop("disabled", false);
}
function bloquoteObject() {
    $.blockUI({ message: '<img src="/Content/images/loading.gif">', css: { border: 'none', background: 'transparent'}, baseZ: 2000 });
}
function desbloqObject() {
    $.unblockUI();
}
function bloquoteModal() {
    $(".modal-content").block({ message: null });
}
function desbloqModal() {
    $(".modal-content").unblock();
}

function bloquoteDiv(div) {
    $(div).block({ message: null, css: { border: 'none', background: 'transparent' }, overlayCSS: { opacity: 0 }, baseZ: 2000 });
}
function desbloqDiv(div) {
    $(div).unblock();
}

function desbloqObjectReport() {
    $.unblockUI();
}
function modalResult(tittle, message) {
    bootbox.dialog({
        message: '<strong>' + message + '<strong/>',
        title: tittle,
        buttons: {
            success: {
                label: "Aceptar",
                className: "btn-success",
            }
        }
    });
}

function myTrim(x) {
    return String(x).replace(/^\s+|\s+$/gm, '');
}
function padCero(str, max) {
    str = str.toString();
    return str.length < max ? padCero("0" + str, max) : str;
}
function ViewReport(divID, nomReporte) {
    bloquoteObject('');
    $("#" + divID).html('');
    //var iframe = '<iframe src="/Content/Reporte/rptInterface.aspx?NOMREPORT=' + nomReporte + '" style="width:100%; height : 750px;"></iframe>';
    //$("#" + divID).html(iframe);
    $("#" + divID).html('<iframe src="/Content/Reporte/rptInterface.aspx?NOMREPORT=' + nomReporte + '" style="width:100%; height : 600px;border:thin;" onload="desbloqObjectReport();"></iframe>');

    console.log(nomReporte);
   // console.log(iframe);
}
function prepareReport(divID, nomReporte, detParam) {
    $.ajax({
        url: '/Reportes/postReportParam',
        type: "POST",
        contentType: "application/json",
        data: JSON.stringify({ detParam: detParam }),
        beforeSend: function () {
            bloquoteObject('');
        },
        success: function (response) {
            var DataObject = response.Object;
            if (DataObject.flag) {
                ViewReport(divID, nomReporte);
            }
            else {
                $("#" + divID).html('');
                $("#" + divID).html('<strong><h3>' + DataObject.message + '</h3></strong>');
            }
            desbloqObject('');
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        desbloqObject('');
        $("#" + divID).html('');
        $("#" + divID).html('<strong><h3>Request Failed: ' + err + '</h3></strong>');
    });
}

function isDate(string) { //string estará en formato dd/mm/yyyy (dí­as < 32 y meses < 13)
    var ExpReg = /^([0][1-9]|[12][0-9]|3[01])(\/|-)([0][1-9]|[1][0-2])\2(\d{4})$/
    return (ExpReg.test(string));
}

function validate_fechaMayorQue(fechaInicial, fechaFinal) {
    var valuesStart = fechaInicial.split("/");
    var valuesEnd = fechaFinal.split("/");

    // Verificamos que la fecha no sea posterior a la actual
    var dateStart = new Date(valuesStart[2], (valuesStart[1] - 1), valuesStart[0]);
    var dateEnd = new Date(valuesEnd[2], (valuesEnd[1] - 1), valuesEnd[0]);
    if (dateStart >= dateEnd) {
        return 0;
    }
    return 1;
}


function dateFormat(objDate) {
    if (objDate == "" || objDate == null) {
        return "";
    }
    else {
        return new Date(objDate.replace('/', '-').replace('/', '-').replace(/(\d{2})-(\d{2})-(\d{4})/, "$2/$1/$3"))
    }
}
function KendoMultiselectValueStr(valor) {
    var str = "";
    $.each(valor, function (index, value) {
        str = str + "," + value;
    });
    return str;
}
$.fn.toggleDisable = function () {
    return this.each(function () {
        if (typeof this.disabled != "undefined") {
            if (this.disabled) {
                //this.disabled = false;
            } else {
                this.disabled = true;
            }
        }
    });
}
$.fn.toggleEnable = function () {
    return this.each(function () {
        if (typeof this.disabled != "undefined") {
            if (this.disabled) {
                this.disabled = false;
            } else {
                //this.disabled = true;
            }
        }
    });
}
$.fn.toggleOnReadonly = function () {
    return this.each(function () {
        if (typeof this.readonly != "undefined") {
            if (this.readonly) {
                //this.disabled = false;
            } else {
                this.readonly = true;
            }
        }
    });
}
$.fn.toggleOffReadonly = function () {
    return this.each(function () {
        if (typeof this.readonly != "undefined") {
            if (this.readonly) {
                this.readonly = false;
            } else {
                //this.disabled = true;
            }
        }
    });
}



function validaTeclas(e, tip) {

    var tecla = document.all ? tecla = e.keyCode : tecla = e.which;

    var soloLetras = "abcdefghijklmnñopqrstuvwxyzABCDEFGHIJKLMNÑOPQRSTUVWXYZ ";
    var soloAlphan = "abcdefghijklmnñopqrstuvwxyzABCDEFGHIJKLMNÑOPQRSTUVWXYZ 0123456789";
    var soloNumero = "0123456789";
    var soloDecima = "0123456789.";
    var sinCeros = "123456789";
    var soloNumerocoma = "0123456789,-";
    var soloTelefonos = "#*0123456789";

    switch (tip) {
        case 'text':
            return (soloLetras.indexOf(String.fromCharCode(tecla)) > -1);
            break;
        case 'alpha':
            return (soloAlphan.indexOf(String.fromCharCode(tecla)) > -1);
            break;
        case 'number':
            return (soloNumero.indexOf(String.fromCharCode(tecla)) > -1);
            break;
        case 'numeric':
            return (soloDecima.indexOf(String.fromCharCode(tecla)) > -1);
            break;
        case 'sinceros':
            return (sinCeros.indexOf(String.fromCharCode(tecla)) > -1);
            break;
        case 'numcoma':
            return (soloNumerocoma.indexOf(String.fromCharCode(tecla)) > -1);
            break;
        case 'telefono':
            return (soloTelefonos.indexOf(String.fromCharCode(tecla)) > -1);
            break;
    }
}

function soloLetras(e) {
    key = e.keyCode || e.which;
    tecla = String.fromCharCode(key).toLowerCase();
    letras = " áéíóúabcdefghijklmnñopqrstuvwxyzÁÉÍÓÚABCDEFGHIJKLMNÑOPQRSTUVWXYZ";
    especiales = "8-37-39-46";

    tecla_especial = false
    for (var i in especiales) {
        if (key == especiales[i]) {
            tecla_especial = true;
            break;
        }
    }

    if (letras.indexOf(tecla) == -1 && !tecla_especial) {
        return false;
    }
}

function campoTelefono(e) {
    key = e.keyCode || e.which;
    tecla = String.fromCharCode(key).toLowerCase();
    letras = "*#0123456789";
    especiales = "8-37-39-46";

    tecla_especial = false
    for (var i in especiales) {
        if (key == especiales[i]) {
            tecla_especial = true;
            break;
        }
    }

    if (letras.indexOf(tecla) == -1 && !tecla_especial) {
        return false;
    }
}

function campoNumero(e) {
    key = e.keyCode || e.which;
    tecla = String.fromCharCode(key).toLowerCase();
    letras = "0123456789";
    especiales = "8-37-39-46";

    tecla_especial = false
    for (var i in especiales) {
        if (key == especiales[i]) {
            tecla_especial = true;
            break;
        }
    }

    if (letras.indexOf(tecla) == -1 && !tecla_especial) {
        return false;
    }
}


function campoFecha(e) {
    key = e.keyCode || e.which;
    tecla = String.fromCharCode(key).toLowerCase();
    letras = "/0123456789";
    especiales = "8-37-39-46";

    tecla_especial = false
    for (var i in especiales) {
        if (key == especiales[i]) {
            tecla_especial = true;
            break;
        }
    }

    if (letras.indexOf(tecla) == -1 && !tecla_especial) {
        return false;
    }
}

function goBack() {
    window.history.back();
}

function isTrue(value) {
    if (typeof (value) == 'string') {
        value = value.toLowerCase();
    }
    switch (value) {
        case true:
        case "true":
        case 1:
        case "1":
        case "on":
        case "yes":
            return true;
        default:
            return false;
    }
}

Date.prototype.addMonths = function (m) {
    var d = new Date(this);
    var years = Math.floor(m / 12);
    var months = m - (years * 12);
    if (years) d.setFullYear(d.getFullYear() + years);
    if (months) d.setMonth(d.getMonth() + months);
    return d;
}
Date.prototype.setToLastDateInMonth = function () {

    this.setDate(1);
    this.setMonth(this.getMonth() + 1);
    this.setDate(this.getDate() - 1);

    return this;
}

function btnImprimir(id) {
    var divImprimir = document.getElementById(id);
    var windowImprimir = window.open(' ', 'Imprimir');
    windowImprimir.document.write(divImprimir.innerHTML);
    windowImprimir.document.close();
    windowImprimir.print();
    windowImprimir.close();
}

function truncateString(str, length) {
    return str.length > length ? str.substring(0, length - 3) + '...' : str
}

function charLimit(limitField, limitNum) {
    if (limitField.value.length > limitNum) {
        limitField.value = limitField.value.substring(0, limitNum);
    }
}

String.prototype.replaceAll = function (str1, str2, ignore) {
    return this.replace(new RegExp(str1.replace(/([\/\,\!\\\^\$\{\}\[\]\(\)\.\*\+\?\|\<\>\-\&])/g, "\\$&"), (ignore ? "gi" : "g")), (typeof (str2) == "string") ? str2.replace(/\$/g, "$$$$") : str2);
}

function ViewReportPDF(divID, Reporte) {
    bloquoteObject('');
    $("#" + divID).html('');
    $("#" + divID).html('<iframe src="data:application/pdf;base64,' + Reporte + '" style="width:100%; height : 100%;border:thin;" onload="desbloqObjectReport();"></iframe>');
}

function activarOtro(elemento, nombreText) {
    console.log(elemento);
    console.log(nombreText);
    /*var posicion = elemento.options.selectedIndex; //posicion
    var valor = elemento.options[posicion].value; //valor
    */var id = $("#idOtro").val();

    if (elemento == id) {
        console.log('11');        
        $(".divCombo" + nombreText).addClass("col-sm-4").removeClass("col-sm-8");
        $(".divInput" + nombreText).removeClass("hidden");
        $("#" + nombreText).val("");
    }
    else {
        console.log('22');
        $(".divCombo" + nombreText).addClass("col-sm-8").removeClass("col-sm-4");
        $(".divInput" + nombreText).addClass("hidden");
        $("#" + nombreText).val("");
    }

}

function errorAddJSToast(errorData) {
    $(".valError").removeClass("valError");
    var text = "<ul>";
    $.each(errorData, function (key, value) {
            if (value != null) {
                if (key == "*") {
                    text += "<li>" + value + "</li>";
                }
                else {
                    $("#" + key).removeClass("valError").addClass("valError");
                    text += "<li>" + value[value.length - 1].ErrorMessage + "</li>";
                }
            }
    });
    text += "</ul>";
    toastr.options = {
        "closeButton": true,
        "debug": false,
        "newestOnTop": false,
        "progressBar": true,
        "positionClass": "toast-bottom-left",
        "preventDuplicates": true,
        "onclick": null,
        "timeOut": "15000"
        /*,
        "timeOut": 0,
        "extendedTimeOut": 0,
        "tapToDismiss": false
        */
    }

    toastr.error(text, "SII-DGAC No se puede continuar");
}

toastr.options = {
    "closeButton": true,
    "debug": false,
    "newestOnTop": false,
    "progressBar": true,
    "positionClass": "toast-bottom-left",
    "preventDuplicates": true,
    "onclick": null,
    "timeOut": "10000"
    
}

function errorAddModelState(divError, listaError, errorData) {
    var $container = $("#" + divError);
    var $ul = $("#" + listaError);

    $container.hide();
    $ul.empty();

    $container.parents("form").find(".form-group").removeClass("has-error");

    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $ul.append("<li>" + value + "</li>");
            }
            else {
                $container.parents("form").find("#" + key).parents(".form-group").addClass("has-error");
                $ul.append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });

    $container.show();
    $("html, body").animate({
        scrollTop: $container.offset().top
    });
}

/**
 * PVEDGAC
 */
function showErrorModelState(form, errorData) {
    var $container = $("#" + form);
    var targetError = $container.data("target-error") || "divError";

    var $divError = $container.find("#" + targetError);
    var $ulListaError = $divError.find("#ulListaError");

    $ulListaError.empty();

    $container.find(".form-group").removeClass("has-error");

    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                $ulListaError.append("<li>" + value + "</li>");
            }
            else {
                $container.find("#" + key).parents(".form-group").addClass("has-error");
                $container.find('[data-ref="' + key + '"]').parents(".form-group").addClass("has-error");
                $ulListaError.append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
            }
        }
    });

    $divError.show();
}

function listShowErrorModelState(form, errors) {
    var $container = $("#" + form);

    var $divError = $container.find("#divError");
    var $ulListaError = $divError.find("#ulListaError");

    $ulListaError.empty();

    $.each(errors, function (index, errorData) {
        $.each(errorData, function (key, value) {
            if (value != null) {
                if (key == "*") {
                    $ulListaError.append("<li>" + value + "</li>");
                }
                else {
                    $ulListaError.append("<li>" + value[value.length - 1].ErrorMessage + "</li>");
                }
            }
        });
    });

    $divError.show();
}

function removeErrorModelState(form) {
    var $container = $("#" + form);

    var $divError = $container.find("#divError");
    var $ulListaError = $divError.find("#ulListaError");

    $divError.hide();
    $ulListaError.empty();

    $container.find(".form-group").removeClass("has-error");
}

function errorModelState(errorData) {
    var message = $('<ul class="text-left display-4">');
    $.each(errorData, function (key, value) {
        if (value != null) {
            if (key == "*") {
                message = '<p class="lead text-muted">' + value + '</p>';
                return false;
            }
            $("<li/>").text(value).appendTo(message);
        }
    });
    return message;
}

function toHoursAndMinutes(totalMinutes) {
    var minutes = totalMinutes % 60;
    var hours = Math.floor(totalMinutes / 60);

    return padCero(hours, 2) + ":" + padCero(minutes, 2);
}

function formatBytes(bytes) {
    var marker = 1024; 
    var decimal = 2; 
    var kiloBytes = marker;
    var megaBytes = marker * marker; 
    var gigaBytes = marker * marker * marker; 

    if (bytes < kiloBytes) {
        return bytes + " Bytes";
    }
    else if (bytes < megaBytes) {
        return (bytes / kiloBytes).toFixed(decimal) + " KB";
    }
    else if (bytes < gigaBytes) {
        return (bytes / megaBytes).toFixed(decimal) + " MB";
    }
    else {
        return (bytes / gigaBytes).toFixed(decimal) + " GB";
    }
}

function excerpt(html, maxLength) {
    var regex = /(<([^>]+)>)/ig;
    var text = html.replace(regex, "");
    maxLength = (typeof maxLength === "number" && maxLength > 0) ? maxLength : 200;
    if (text.length > maxLength) {
        text = text.substring(0, maxLength) + "[...]";
    }
    return text;
}

$(document).on("click", ".modal-dialog label:not(radio-inline, checkbox-inline)", function (e) {
    var inputID = $(this).attr("for");
    if (inputID) {
        e.preventDefault();
        $(this).parents("form").find("#" + inputID).focus();
    }
});

$(document).on("input propertychange", ".input-val-number", function (e) {
    this.value = this.value.replace(/[^\d]/g, "");
});

$(document).on("input propertychange", ".input-val-name", function (e) {
    this.value = this.value.replace(/[^a-zA-ZàáâäãåąčćęèéêëėįìíîïłńòóôöõøùúûüųūÿýżźñçčšžÀÁÂÄÃÅĄĆČĖĘÈÉÊËÌÍÎÏĮŁŃÒÓÔÖÕØÙÚÛÜŲŪŸÝŻŹÑßÇŒÆČŠŽ∂ð ,.'-]/g, "");
});

$(document).on("input propertychange", ".input-val-email", function (e) {
    this.value = this.value.replace(/[^\w@.-]/gi, "");
});

$(document).on("input propertychange", ".input-val-alpha", function () {
    this.value = this.value.replace(/[^a-zA-Z0-9]/g, "");
});

$(document).on("click", ".rptModalMTC", function (e) {
    e.preventDefault();

    var url = $(this).attr("data-url");

    var seccionModal = ".seccionModalReporte";
    var seccionContenedor = ".contenedorReporte";

    $.ajax({
        url: url,
        beforeSend: function () {
            bloquoteObject();
            bloquoteModal();
        },
        success: function (data) {
            desbloqObject();
            desbloqModal();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        }
    });
});

$(document).on("click", ".downloadMTC", function (e) {
    e.preventDefault();

    var url = $(this).attr("data-url");

    bloquoteObject();

    $.fileDownload(url, {
        httpMethod: "POST",
        successCallback: function (url) {
            desbloqObject();
        },
        failCallback: function (responseHtml, url) {
            desbloqObject();
        }
    });
    return false;
});

$(document).on("click", ".panel-heading span.clickable", function (e) {
    var $this = $(this);
    if (!$this.hasClass("panel-collapsed")) {
        $this.closest(".panel").find(".panel-body").slideUp();
        $this.addClass("panel-collapsed");
        $this.find("i").removeClass("glyphicon-chevron-up").addClass("glyphicon-chevron-down");
    } else {
        $this.closest(".panel").find(".panel-body").slideDown();
        $this.removeClass("panel-collapsed");
        $this.find("i").removeClass("glyphicon-chevron-down").addClass("glyphicon-chevron-up");
    }
})

function execMyInsertImage(target, url) {
    var editor = $("#" + target).data("kendoEditor");
    var seltext = editor.selectedHtml();

    var $content = $("<div>").html(seltext)
    var $img = $content.find("img:first");

    if ($img.length > 0) {
        modalAjaxRequestGet2(url, null, null, "TARGET=" + target + "&URL_SAVE_FILE=" + $img.prop("alt") + "&WIDTH=" + $img.prop("width") + "&HEIGHT=" + $img.prop("height"));
    } else {
        var uploadInput = $("<input type='file' accept = 'image/png, image/jpeg' />");
        uploadInput.click();
        uploadInput.on("change", function (e) {
            if (this.files && this.files[0]) {
                var formData = new FormData();
                formData.append("XURL_SAVE_FILE", this.files[0]);
                $.ajax({
                    type: "POST",
                    dataType: "json",
                    url: "/PveUpload/UploadSaveFile",
                    processData: false,
                    contentType: false,
                    data: formData,
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {
                        if (!data.Rpta) {
                            bootbox.alert({
                                size: "small",
                                title: "Upload",
                                message: "Se ha producido un error al subir el archivo."
                            });
                        } else {
                            modalAjaxRequestGet2(url, null, null, "TARGET=" + target + "&URL_SAVE_FILE=" + data.Message);
                        }
                        desbloqObject();
                    }
                });
            }
        });
    }
}

$.fn.extend({
    files: function (i) {
        var elem = this[0];
        if (elem && elem.type == "file" && elem.files) {
            return (typeof i !== "undefined") ? elem.files[i] : elem.files;
        }
        return null;
    },
    isTrulyEmpty: function () {
        var val = $(this).val();
        if (typeof val !== "string") return true;

        val = val.replace(/<[^>]*>/g, '');
        val = val.replace(/&nbsp;/gi, ' ');
        val = val.replace(/\s+/g, '');

        return val.length === 0;
    },
    intVal: function () {
        var val = $(this).val();
        var intValue = parseInt(val, 10);
        if (val === null || val === undefined || isNaN(intValue)) {
            return 0;
        }
        return intValue;
    },
    boolVal: function () {
        var val = $(this).val();
        if (typeof val === "string") {
            val = val.toLowerCase();
        }
        switch (val) {
            case true:
            case "true":
            case 1:
            case "1":
            case "on":
            case "yes":
                return true;
            default:
                return false;
        }
    }
});

function clearInputs(form) {
    var targetError = $("#" + form).data("target-error") || "divError";

    $("#" + form).find(".form-group").removeClass("has-error");
    $("#" + form).find("#" + targetError).hide();

    $("#" + form).find("input:not(.k-input)").each(function (index, elem) {
        if ($(elem).parents(".k-grid").length) {
            return;
        }
        if ($(elem).is(':checkbox')) {
            $(elem).prop("checked", false);
        } else if ($(elem).is(':radio')) {
            
        } else if ($(elem).hasClass("input-val-number")) {
            $(elem).val("0");
        } else {
            $(elem).val("");
        }
        $("#" + form).find("[data-for='" + $(elem).prop("name") + "']").html("");
    });
    $("#" + form).find("textarea").each(function (index, elem) {
        if ($(elem).data("kendoEditor")) {
            $(elem).data("kendoEditor").value("");
        } else {
            $(elem).val("");
        }
    });
    //$("#" + form).find("textarea").each(function (index, elem) {
    //    if ($(elem).data("kendoEditor")) {
    //        $(elem).data("kendoEditor").value("");
    //    } else {
    //        $(elem).val("");
    //    }
    //});
    $("#" + form).find("select").each(function (index, elem) {
        if ($(elem).data("kendoDropDownList")) {
            $(elem).data("kendoDropDownList").value("");
        } else if ($(elem).data("kendoComboBox")) {
            $(elem).data("kendoComboBox").value("");;
        } else {
            $(elem).val("");
        }
    });
}

var Validators = {
    required: function (value) {
        return $.trim(value) == "";
    },
    requiredIf: function (value, condition) {
        return condition && $.trim(value) == "";
    },
    max: function (value, type, max) {
        if (value) {
            var size = (type == "file" ? value.size : value.length);
            return size > max;
        }
        return false;
    },
    unique: function (value, control, data) {
        var items = $.grep(data, function (item) {
            return item[control] == value;
        });

        return items.length > 0;
    }
}

function validateInputs(form, validationData) {
    var errors = {};
    var rpta = true;
    $(validationData).each(function (index, validation) {
        var value = $("#" + form).find("#" + validation.control).val();
        var label = $("#" + form).find("[for='" + validation.control + "']:not(.sr-only)").text()
            || $("#" + form).find("[data-ref-for='" + validation.control + "']").text()
            || ucwords($("#" + form).find("#" + validation.control).attr("placeholder"), true)
            || validation.control;
        var type = $("#" + form).find("#" + validation.control).attr("type");
        var errorData = [];
        $(validation.validators).each(function (index, validator) {
            if (typeof validator === "string") {
                validator = { "rule": validator.split(":")[0], param: validator.split(":")[1] };

                switch (validator.rule) {
                    case "requiredIf":
                        var condition = $("#" + form).find("#" + validator.param).is(":checked");
                        if (Validators[validator.rule](value, condition)) {
                            errorData.push({ ErrorMessage: "El campo " + label + " es obligatorio." });
                        }
                        break;
                    case "max":
                        var size = parseInt(validator.param);
                        var _value = (type == "file"
                            ? $("#" + form).find("#" + validation.control).files(0)
                            : value);
                        if (Validators[validator.rule](_value, type, size)) {
                            if (type == "file") {
                                errorData.push({ ErrorMessage: "El campo " + label + " no puede ser mayor que " + formatBytes(size) });
                            } else {
                                errorData.push({ ErrorMessage: "El campo " + label + " no debe contener más de " + size + " caracteres." });
                            }
                        }
                        break;
                    case "unique":
                        if (Validators[validator.rule](value, validation.control, validator.param)) {
                            errorData.push({ ErrorMessage: "El campo " + label + " ya está en uso." });
                        }
                        break;
                    default:
                        if (Validators[validator.rule](value)) {
                            errorData.push({ ErrorMessage: "El campo " + label + " es obligatorio." });
                        }
                        break;
                }
            } else if (typeof validator === "function") {
                validator(value, errorData);
            } else {
                console.log("Error: typeof validator === ", typeof validator);
            }
        });
        if (errorData.length > 0) {
            errors[validation.control] = errorData;
            rpta = false;
        }
    });
    
    if (!$.isEmptyObject(errors)) {
        showErrorModelState(form, errors);
    } else {
        var targetError = $("#" + form).data("target-error") || "divError";
        
        $("#" + form).find(".form-group").removeClass("has-error");
        $("#" + form).find("#" + targetError).hide();
    }
    return rpta;
}

function flattenTree(tree) {
    const result = [];

    function traverse(node) {
        result.push({
            id: node.id,
            text: node.text,
            checked: node.checked,
            parentId: node.parentId,
            uid: node.uid
        });

        if (node.items && node.items.length > 0) {
            $(node.items).each(function (i, item) {
                traverse(item);
            });
        }
    }

    $(tree).each(function (i, node) {
        traverse(node);
    });

    return result;
}

function formatUrl(url) {
    url = url.replace(/^\/+|\/+$/g, "");

    var segments = url.split("/");

    var controllerName = segments[0] || "";
    var actionName = segments[1] || "Index";

    return "/" + controllerName + "/" + actionName;
}

function hasPermission(url) {
    var results =  $.grep(listaAccesos, function (item, i) {
        return formatUrl(item) == formatUrl(url);
    })

    return results.length > 0;
}

function removeAccents(str) {
    const acentos = { "á": "a", "é": "e", "í": "i", "ó": "o", "ú": "u", "Á": "A", "É": "E", "Í": "I", "Ó": "O", "Ú": "U" };
    var results = $.map(str.split(""), function (val) {
        return acentos[val] || val;
    })

    return results.join("");
}

function isEmptyCleanString(input) {
    if (typeof input !== "string") return true;

    const sinHTML = input.replace(/<[^>]*>/g, '');
    const limpio = sinHTML.replace(/\s+/g, '');

    return limpio.length === 0;
}

function ucwords(str, force) {
    str = force ? str.toLowerCase() : str;
    return str.replace(/(\b)([a-zA-Z])/g, function (firstLetter) {
        return firstLetter.toUpperCase();
    });
}

function leftPad(value, length) {
    value = String(value);
    length = length - value.length;
    if (length > 0) 
        return ("0".repeat(length) + value);
    return value;
}

function getMonth(i) {
    const meses = [
        "ENERO",
        "FEBRERO",
        "MARZO",
        "ABRIL",
        "MAYO",
        "JUNIO",
        "JULIO",
        "AGOSTO",
        "SEPTIEMBRE",
        "OCTUBRE",
        "NOVIEMBRE",
        "DICIEMBRE"
    ];
    if (i < 1 || i > 12) {
        return "";
    }
    return meses[i - 1];
}