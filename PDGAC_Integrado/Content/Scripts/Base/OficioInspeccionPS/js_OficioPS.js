$(document).ready(function () {

    $("#NUMERO_OFICIO").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    $("#ID_ACRONIMO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#ID_PERSONA_NATURAL").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#ID_INSPECTOR").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#ID_CARGO").css({ "width": "100%", "height": "auto" }).kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#FECHA_OFICIO").kendoDatePicker();

    //$('#OBS_CUERPO').summernote({
    //    toolbar: [
    //      ['fontsize', ['fontsize']],
    //      ['fontname', ['fontname']],
    //      ['paragraph', ['paragraph']],
    //      ['strikethrough', ['strikethrough']],
    //      ['color', ['color']],
    //      ['italic', ['italic']],
    //      ['underline', ['underline']],
    //      ['bold', ['bold']],
    //      ['ul', ['ul']],
    //      ['ol', ['ol']],
    //      ['clear', ['clear']],
    //      ['view', ['codeview']]/*,
    //      ['insert', ['link']],*/

    //    ]
    //});

    //$('#OBS_PRUEBA').summernote({
    //    toolbar: [
    //      ['fontsize', ['fontsize']],
    //      ['fontname', ['fontname']],
    //      ['paragraph', ['paragraph']],
    //      ['strikethrough', ['strikethrough']],
    //      ['color', ['color']],
    //      ['italic', ['italic']],
    //      ['underline', ['underline']],
    //      ['bold', ['bold']],
    //      ['ul', ['ul']],
    //      ['ol', ['ol']],
    //      ['clear', ['clear']],
    //      ['view', ['codeview']]/*,
    //      ['insert', ['link']],*/

    //    ]
    //});

    //$('#OBS_ACCION').summernote({
    //    toolbar: [
    //      ['fontsize', ['fontsize']],
    //      ['fontname', ['fontname']],
    //      ['paragraph', ['paragraph']],
    //      ['strikethrough', ['strikethrough']],
    //      ['color', ['color']],
    //      ['italic', ['italic']],
    //      ['underline', ['underline']],
    //      ['bold', ['bold']],
    //      ['ul', ['ul']],
    //      ['ol', ['ol']],
    //      ['clear', ['clear']],
    //      ['view', ['codeview']]/*,
    //      ['insert', ['link']],*/

    //    ]
    //});

    $("#btnSaveOficio").click(function () {        
        saveOficioPS();
    });

    $("#btnCancelOficio").click(function () {
        var Id_Inspeccion = $("#XID_PLAN_ANUAL_PS").val();
        url = "/PruebaSeguridad/PruebaSeguridad?Index=" + Id_Inspeccion;
        bloquoteObject();
        window.location = url;        

    });

    $('a[data-toggle="tab"]').on('click', function () {
        if ($(this).parent('li').hasClass('disabled')) {
            return false;
        };
    });


    //OFICIO
    loadOficio();

    $("#gridVerOficios").on("click", ".k-grid-EditarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/OficioInspeccionPS/EditarOficio',
            type: 'POST',
            data: JSON.stringify({ Index: dataItem.XID_OFICIO_INSPECCION_PS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                } else {
                    var obj = data.l_Oficio

                    console.log(obj);

                    $("#XID_OFICIO_INSPECCION_PS").val(obj.XID_OFICIO_INSPECCION_PS);
                    $("#NUMERO_OFICIO").val(obj.NUMERO_OFICIO);
                    $("#SIGLAS_OFICIO").val(obj.SIGLAS_OFICIO);
                    $("#ID_PERSONA_JURIDICA").val(obj.ID_PERSONA_JURIDICA);
                    $("#FECHA_OFICIO").data("kendoDatePicker").value(obj.FECHA_OFICIO);
                    $("#ID_ACRONIMO").data("kendoComboBox").value(obj.ID_ACRONIMO);
                    $("#ID_PERSONA_NATURAL").data("kendoComboBox").value(obj.ID_PERSONA_NATURAL);
                    $("#DIRECCION").val(obj.DIRECCION);
                    $('#OBS_CUERPO').val(obj.OBS_CUERPO);
                    $('#OBS_PRUEBA').val(obj.OBS_PRUEBA);
                    $('#OBS_ACCION').val(obj.OBS_ACCION);
                    $("#ID_INSPECTOR").data("kendoComboBox").value(obj.ID_INSPECTOR);
                    $("#ID_CARGO").data("kendoComboBox").value(obj.ID_CARGO);
                    
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    });

    $("#gridVerOficios").on("click", ".k-grid-DescargarOficio", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        var strRuta = "/OficioInspeccionPS/DescargarOficio?"
        strRuta += "Index=" + dataItem.XID_OFICIO_INSPECCION_PS;
        
        window.open(strRuta);

    });

    $("#gridVerOficios").on("click", ".k-grid-SubirExtranet", function (e) {
        e.preventDefault();
        var grid = $("#gridVerOficios").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/OficioInspeccionPS/EnviarExtranet',
            type: 'POST',
            data: JSON.stringify({ Index: dataItem.XID_OFICIO_INSPECCION_PS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                //console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                } else {                    
                    bootbox.alert("Se subio el archivo a la extranet");
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    });

});


function saveOficioPS() {
    if (validDatos()) {

        var T_GENM_OFICIO_INSPECCION_PS = {
            XID_OFICIO_INSPECCION_PS: $("#XID_OFICIO_INSPECCION_PS").val(),
            XID_INSPECCION_PS: $("#XID_INSPECCION_PS").val(),
            ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
            FECHA_OFICIO: $("#FECHA_OFICIO").data("kendoDatePicker").value(),
            NUMERO_OFICIO: $("#NUMERO_OFICIO").val(),
            SIGLAS_OFICIO: $("#SIGLAS_OFICIO").val(),
            ID_ACRONIMO: $("#ID_ACRONIMO").val(),
            ID_PERSONA_NATURAL: $("#ID_PERSONA_NATURAL").data("kendoComboBox").value(),
            ID_INSPECTOR: $("#ID_INSPECTOR").data("kendoComboBox").value(),
            ID_CARGO: $("#ID_CARGO").data("kendoComboBox").value(),
            DIRECCION: $("#DIRECCION").val(),
            OBS_ACCION: $("#OBS_ACCION").val(),
            OBS_PRUEBA: $("#OBS_PRUEBA").val(),
            OBS_CUERPO: $("#OBS_CUERPO").val()
        };

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/OficioInspeccionPS/SaveOficioPS',
            type: 'POST',
            data: JSON.stringify({ objOficioPS: T_GENM_OFICIO_INSPECCION_PS }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divErrorOficio", "ulListaErrorOficio", data.errores);
                } else {
                    loadOficio();
                    //$("#contenedor").modal('hide');
                    //window.location = '/ContenidoListaDSA/Index?Index=' + data.listaverificacion;
                }
                desbloqObject();
            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

    }


}

function validDatos() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#NUMERO_OFICIO").val().trim() == "0" || $("#NUMERO_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_OFICIO": [{ ErrorMessage: "Debe ingresar un número de oficio valido" }] })
    }
    if ($("#SIGLAS_OFICIO").val().trim() == "") {
        flg = false;
        objData.push({ "SIGLAS_OFICIO": [{ ErrorMessage: "Debe ingresar la sigla" }] })
    }
    if ($("#ID_ACRONIMO").data("kendoComboBox").value() == null || $("#ID_ACRONIMO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_ACRONIMO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_ACRONIMO": [{ ErrorMessage: "Debe seleccionar el acronimo" }] })
    }
    if ($("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == null || $("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PERSONA_NATURAL_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PERSONA_NATURAL": [{ ErrorMessage: "Debe seleccionar al representante" }] })
    }
    if ($("#DIRECCION").val().trim() == "") {
        flg = false;
        objData.push({ "DIRECCION": [{ ErrorMessage: "Debe ingresar la direccion" }] })
    }
    if ($("#OBS_CUERPO").val().trim() == "") {
        flg = false;
        objData.push({ "DIRECCION": [{ ErrorMessage: "Debe ingresar el cuerpo del Oficio" }] })
    }
    if ($("#OBS_PRUEBA").val().trim() == "") {
        flg = false;
        objData.push({ "OBS_PRUEBA": [{ ErrorMessage: "Debe ingresar la descripcion de la prueba" }] })
    }
    if ($("#OBS_ACCION").val().trim() == "") {
        flg = false;
        objData.push({ "OBS_ACCION": [{ ErrorMessage: "Debe ingresar la accion correctiva" }] })
    }

    if (flg) {
        $("#divErrorOficio").hide();
    }
    else {
        $("#divErrorOficio").html('<strong>No se puede grabar</strong><ul id="ulListaErrorOficio"></ul>');
        errorAddJS("divErrorOficio", "ulListaErrorOficio", objData)
    }

    return flg;
}

function loadOficio() {

    $("#gridVerOficios").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/OficioInspeccionPS/ListarOficios",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ objInspeccion: $("#XID_INSPECCION_PS").val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_GENM_VER_OFICIOS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_OFICIO_INSPECCION_PS: { type: "string" },
                    XID_INSPECCION_PS: { type: "string" },
                    SIGLAS_OFICIO: { type: "string" },
                    XFECHA_OFICIO: { type: "string" },
                    XFECHA_OFICIO: { type: "string" },
                    NOMBRE_REPRESENTANTE: { type: "string" }
                }
            }
        },
        pageSize: 10,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridVerOficios").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: true,
        //selectable: true,
        //height: 400,
        columns: [
            {
                field: "XID_OFICIO_INSPECCION_PS",
                title: "XID_OFICIO_INSPECCION_PS",
                hidden: true
            }, {
                field: "XID_INSPECCION_PS",
                title: "XID_INSPECCION_PS",
                hidden: true
            }, {
                field: "SIGLAS_OFICIO",
                title: "Nº OFICIO",
                width: 170
            }, {
                field: "XFECHA_OFICIO",
                title: "FECHA OFICIO",
                width: 170
            }, {
                field: "NOMBRE_REPRESENTANTE",
                title: "NOMBRE REPRESENTANTE",
                width: 170
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EditarOficio' data-toggle='tooltip' data-placement='bottom' title='Editar Oficio'><span class='glyphicon glyphicon-pencil'></span></a> " +
                            "<a class='btn btn-primary btn-xs k-grid-DescargarOficio' data-toggle='tooltip' data-placement='bottom' title='Descargar Oficio'><span class='glyphicon glyphicon-download-alt'></span></a> " +
                            "<a class='btn btn-primary btn-xs k-grid-SubirExtranet' data-toggle='tooltip' data-placement='bottom' title='Subir Oficio Extranet'><span class='glyphicon glyphicon-export'></span></a> " +
                            "</div>",
                width: 50
            }/*, {
                field: "FLG_VALIDA_OFI",
                title: "FLG_VALIDA_OFI",
                hidden: true
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "#if (FLG_VALIDA_OFI == 0) {# <a class='btn btn-primary btn-xs k-grid-EditarOficio' data-toggle='tooltip' data-placement='bottom' title='Editar Oficio'><span class='glyphicon glyphicon-pencil'></span></a> #} # " +
                            "#if (FLG_VALIDA_OFI == 0) {# <a class='btn btn-primary btn-xs k-grid-ValidarOficio' data-toggle='tooltip' data-placement='bottom' title='Validar Oficio'><span class='glyphicon glyphicon-ok'></span></a> #} # " +
                            "<a class='btn btn-primary btn-xs k-grid-DescargarOficio' data-toggle='tooltip' data-placement='bottom' title='Descargar Oficio'><span class='glyphicon glyphicon-download-alt'></span></a> " +
                            "</div>",
                width: 50
            }*/]
    }).data("kendoGrid");

}