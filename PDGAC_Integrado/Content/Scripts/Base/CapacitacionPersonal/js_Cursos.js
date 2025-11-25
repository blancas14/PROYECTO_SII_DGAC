$(document).ready(function () {
    
    $("#XID_ANO").kendoComboBox({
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

    $("#XID_MES").kendoComboBox({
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

    $("#XID_ESFERA_INSTRUCCION").kendoComboBox({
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

    $("#XID_CURSO").kendoComboBox({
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

    $("#XID_INSTITUCION").kendoComboBox({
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

    $("#XID_CIUDAD").kendoComboBox({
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

    $("#HORAS").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });
    $("#MINUTOS").autoNumeric('init', { vMin: '0', vMax: '59', aSep: '', aDec: '.' });

    cargarCursosDGAC();

    $("#btnNewCursos").bind("click", function () {
        GuardarCursos();
    });

    $("#btnModifyCursos").bind("click", function () {
        GuardarCursos();
    });

    $("#btnCancelCursos").bind("click", function () {
        $(".valError").removeClass("valError");
        ResetForm();
    });

    $("#btnRegInstruccion").bind("click", function () {
        $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").value("");
        RegistrarInstruccion();
    });

    $("#gridCursosDGAC").on("click", ".k-grid-EliminarCurso", function (e) {
        e.preventDefault();
        var grid = $("#gridCursosDGAC").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));

        $(".valError").removeClass("valError");
        $("#divErrorCursos").hide();
        var _alert = "";
        var parrafo = "";
        if (dataItem.FLG_CATEGORIZADO) {
            parrafo = "<br><div class='alert alert-info'><b>NOTA:</b> Si elimina un curso asociado a una categoria, se eliminara el curso y todo tipo de relacion con su categoria o curso de especialidad.</div>"
            _alert = parrafo + "El curso <b>" + dataItem.DESC_CURSO + "</b> ya se encuentra asociado a la categoria <b>" + dataItem.DESC_CAT_ESP + "</b>. ¿Esta seguro de continuar ?";
        }
        else {
            _alert = "Esta seguro de eliminar el curso <b>" + dataItem.DESC_CURSO + "</b> ?";
        }

        bootbox.confirm(_alert, function (res) {
            if (res) {
                
                var T_GENM_CAPACITACION_PERSONAL = {
                    XID_CAPACITACION_PERSONAL: dataItem.XID_CAPACITACION_PERSONAL                   
                }

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/CapacitacionPersonal/EliminarCursos',
                    type: 'POST',
                    data: JSON.stringify({ objCursos: T_GENM_CAPACITACION_PERSONAL }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divErrorCursos", "ulListaErrorCursos", data.errores);
                        } else {
                            $('#gridCursosDGAC').data('kendoGrid').dataSource.read();
                            $('#gridCursosDGAC').data('kendoGrid').refresh();
                        }
                        ResetForm();
                        desbloqObject();

                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    console.log("Request Failed: " + err);
                    desbloqObject();
                });

            }
        });

    });

    $("#gridCursosDGAC").on("click", ".k-grid-EditarCurso", function (e) {
        e.preventDefault();


        var grid = $("#gridCursosDGAC").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        
        $("#XID_ANO").data("kendoComboBox").enable(true);
        $("#XID_MES").data("kendoComboBox").enable(true);
        $("#XID_CURSO").data("kendoComboBox").enable(true);
        $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").enable(true);
        $("#XID_INSTITUCION").data("kendoComboBox").enable(true);
        $("#XID_CIUDAD").data("kendoComboBox").enable(true);
        $("#HORAS").removeAttr("disabled");
        $("#MINUTOS").removeAttr("disabled");


        $(".valError").removeClass("valError");
        $("#divErrorCursos").hide();

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/CapacitacionPersonal/EditarCursos',
            type: 'POST',
            data: JSON.stringify({ Index: dataItem.XID_CAPACITACION_PERSONAL }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddModelo("divErrorCursos", "ulListaErrorCursos", data.errores);
                } else {

                    var obj = data.l_CargarPersonal
                    console.log(obj);

                    $("#XID_CAPACITACION_PERSONAL").val(obj[0].XID_CAPACITACION_PERSONAL);

                    $("#XID_ANO").data("kendoComboBox").value(obj[0].XID_ANO);
                    $("#XID_ANO").data("kendoComboBox").text(obj[0].DESC_ANIO);

                    $("#XID_MES").data("kendoComboBox").value(obj[0].XID_MES);
                    $("#XID_MES").data("kendoComboBox").text(obj[0].DESC_MES);

                    $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").value(obj[0].XID_ESFERA_INSTRUCCION);
                    $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").text(obj[0].DESC_ESFERA);

                    $("#XID_CURSO").data("kendoComboBox").value(obj[0].XID_CURSO);
                    $("#XID_CURSO").data("kendoComboBox").text(obj[0].DESC_CURSO);

                    $("#XID_INSTITUCION").data("kendoComboBox").value(obj[0].XID_INSTITUCION);
                    $("#XID_INSTITUCION").data("kendoComboBox").text(obj[0].DESC_INSTITUCION);

                    $("#XID_CIUDAD").data("kendoComboBox").value(obj[0].XID_CIUDAD);
                    $("#XID_CIUDAD").data("kendoComboBox").text(obj[0].DESC_CIUDAD);

                    $("#HORAS").val(obj[0].HORAS);
                    $("#MINUTOS").val(obj[0].MINUTOS);

                    $("#btnCancelChanges").show();
                    $("#btnSaveChanges").hide();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });

            
        

    });
    

    $("#gridCursosDGAC").on("click", ".k-grid-RptDownload", function (e) {
        e.preventDefault();
        var grid = $("#gridCursosDGAC").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));

        $(".valError").removeClass("valError");
        $("#divErrorCursos").hide();

        window.open('/CapacitacionPersonal/_DownloadDocumento?XID_CAPACITACION_FILE=' + dataItem.XID_CAPACITACION_FILE, '_blank');
    });


    $("#gridCursosDGAC").on("click", ".BlockCursoCat", function (e) {
        e.preventDefault();

        $(".valError").removeClass("valError");
        $("#divErrorCursos").hide();

        $("#XID_ANO").data("kendoComboBox").enable(false);
        $("#XID_MES").data("kendoComboBox").enable(false);
        $("#XID_CURSO").data("kendoComboBox").enable(false);
        $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").enable(false);
        $("#XID_INSTITUCION").data("kendoComboBox").enable(false);
        $("#XID_CIUDAD").data("kendoComboBox").enable(false);
        $("#HORAS").attr("disabled", "disabled");
        $("#MINUTOS").attr("disabled", "disabled");
    });
});

/*
function cargarCursos() {

    $("#gridCursosDGAC").html('');


    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CapacitacionPersonal/ListarCursos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_TRABAJADOR').val(), page: options.page, pageSize: options.pageSize });
            }
        },
        schema: {
            data: "l_T_GENM_CURSOS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CAPACITACION_PERSONAL: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    DESC_MES: { type: "string" },
                    DESC_ESFERA: { type: "string" },
                    DESC_CURSO: { type: "string" },
                    DESC_INSTITUCION: { type: "string" },
                    DESC_PAIS: { type: "string" },
                    DESC_CIUDAD: { type: "string" },
                    HORAS_MINUTOS: { type: "string" }

                }
            }
        },
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true
    });

    var grid = $("#gridCursosDGAC").kendoGrid({

        dataSource: dataSource,
        pageable: true,
        columns: [
            {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='k-button k-button-icontext k-grid-EliminarCurso'><span class='k-icon k-cancel'></span>Eliminar</a> " +
                            "</div>",
                width: 120
            }, {
                field: "XID_CAPACITACION_PERSONAL",
                title: "XID_CAPACITACION_PERSONAL",
                hidden: true
            }, {
                field: "DESC_ANIO",
                title: "<div align='center'>AÑO</div>",
                width: 130
            }, {
                field: "DESC_MES",
                title: "<div align='center'>MES</div>",
                width: 200
            }, {
                field: "DESC_ESFERA",
                title: "<div align='center'>INSTRUCCIÓN</div>",
                width: 200
            }, {
                field: "DESC_CURSO",
                title: "<div align='center'>CURSO</div>",
                width: 250
            }, {
                field: "DESC_INSTITUCION",
                title: "<div align='center'>INSTITUCIÓN</div>",
                width: 200
            }, {
                field: "HORAS_MINUTOS",
                title: "<div align='center'>HORAS</div>",
                width: 80
            }]
    }).data("kendoGrid");

}

*/

function cargarCursosDGAC() {

    $("#gridCursosDGAC").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/CapacitacionPersonal/ListarCursos",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_TRABAJADOR').val() });
            }
        },
        schema: {
            data: "l_T_GENM_CURSOS",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_CAPACITACION_PERSONAL: { type: "string" },
                    DESC_ANIO: { type: "string" },
                    DESC_MES: { type: "string" },
                    DESC_ESFERA: { type: "string" },
                    DESC_CURSO: { type: "string" },
                    DESC_INSTITUCION: { type: "string" },
                    DESC_PAIS: { type: "string" },
                    DESC_CIUDAD: { type: "string" },
                    HORAS_MINUTOS: { type: "string" },
                    FLG_CATEGORIZADO: { type: "boolean" },
                    FLG_FILE: { type: "boolean" },
                    DESC_CAT_ESP: { type: "string" },
                    XID_CAPACITACION_FILE: { type: "string" }
                }
            }
        }/*,
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,*//*
        pageSize: 5,
        serverPaging: true,
        serverFiltering: true,
        serverSorting: true*/
    });

    var grid = $("#gridCursosDGAC").kendoGrid({

        dataSource: dataSource,
        resizable: true,
        height: "350px",
        scrollable: true,
        filterable: {
            mode: "row"
        },
        //pageable: true,
        columns: [
            {
                title: "<div align=center title='Constancia digital'><i class='fa fa-file-pdf-o' aria-hidden='true'></i></div>",
                template: " <div align=center> " +
                            "# if (FLG_FILE == true) {#" +
                            "<a class='btn btn-default btn-sm k-grid-RptDownload' data-toggle='tooltip' data-placement='bottom' title='Descargar contancia del curso'><span class='glyphicon glyphicon-download-alt'></span></a>" +
                            "# } # "+
                            "</div>",
                width: 60
            }, {
                field: "XID_CAPACITACION_PERSONAL",
                title: "XID_CAPACITACION_PERSONAL",
                hidden: true
            }, {
                field: "DESC_ANIO",
                title: "<div align='center'>AÑO</div>",
                width: 150,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            }, {
                field: "DESC_MES",
                title: "<div align='center'>MES</div>",
                width: 200,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            }, {
                field: "DESC_ESFERA",
                title: "<div align='center'>INSTRUCCIÓN</div>",
                width: 200,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            }, {
                field: "DESC_CURSO",
                title: "<div align='center'>CURSO</div>",
                width: 350,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            }, {
                field: "DESC_INSTITUCION",
                title: "<div align='center'>INSTITUCIÓN</div>",
                width: 200,
                filterable: {
                    cell: {
                        operator: "contains",
                        suggestionOperator: "contains"
                    }
                }
            }, {
                field: "HORAS_MINUTOS",
                title: "<div align='center'>HORAS</div>",
                width: 80,
                filterable: false
            }, /*{
                title: "<div align=center title='Acciones'>[...]</div>",
                template: " <div align=center> " +
                            "# if (FLG_CATEGORIZADO == false) {#" +
                            "<a class='btn btn-default btn-xs k-grid-EditarCurso' data-toggle='tooltip' data-placement='bottom' title='Editar Curso'><span class='fa fa-pencil'></span></a>" +"&nbsp;"+
                            "<a class='btn btn-danger btn-xs k-grid-EliminarCurso' data-toggle='tooltip' data-placement='bottom' title='Eliminar Curso'><span class='glyphicon glyphicon-trash'></span></a>" +
                            "# } else {# <span role='button' title='CURSO CATEGORIZADO' class='text-success fa fa-check k-grid-EditarCurso BlockCursoCat'></span> #} #" +
                            "</div>",
                width: 75
            }, */{
                title: "<div align=center title='Acciones'>[...]</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-default btn-xs k-grid-EditarCurso' data-toggle='tooltip' data-placement='bottom' title='Editar Curso'><span class='fa fa-pencil'></span></a>" + "&nbsp;" +
                            "<a class='btn btn-danger btn-xs k-grid-EliminarCurso' data-toggle='tooltip' data-placement='bottom' title='Eliminar Curso'><span class='glyphicon glyphicon-trash'></span></a>" +
                            "</div>",
                width: 75
            }]
    }).data("kendoGrid");

}

function GuardarCursos() {

    if (validaCursos()) {

        var formData = new FormData();

        var totalFiles = document.getElementById("DOCUMENTO_ADJUNTO").files.length;

        for (var i = 0; i < totalFiles; i++) {
            var file = document.getElementById("DOCUMENTO_ADJUNTO").files[i];
            formData.append("Documento_Adjunto", file);
        }
        
        formData.append("XID_CAPACITACION_PERSONAL", $("#XID_CAPACITACION_PERSONAL").val().trim());
        formData.append("XID_TRABAJADOR", $("#XID_TRABAJADOR").val().trim());
        formData.append("XID_ANO", $("#XID_ANO").data("kendoComboBox").value());
        formData.append("XID_MES", $("#XID_MES").data("kendoComboBox").value());
        formData.append("XID_ESFERA_INSTRUCCION", $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").value());
        formData.append("XID_CURSO", $("#XID_CURSO").data("kendoComboBox").value());
        formData.append("XID_INSTITUCION", $("#XID_INSTITUCION").data("kendoComboBox").value());
        formData.append("HORAS", $("#HORAS").val().trim());
        formData.append("MINUTOS", $("#MINUTOS").val().trim());
        formData.append("XID_CIUDAD", $("#XID_CIUDAD").data("kendoComboBox").value());

        $.ajax({
            type: 'POST',
            url: '/CapacitacionPersonal/SaveCursos',
            data: formData,
            datatype: 'json',
            contentType: false,
            processData: false,
            beforeSend: function () {
                bloquoteObject();
                $("#btnNewCursos").prop("disabled", true);
            },
            success: function (data) {
                if (!data.rpta) {
                    errorAddModelo("divErrorCursos", "ulListaErrorCursos", data.errores);
                } else {

                    $("body").find(".CURSOS_DGAC").data('kendoGrid').dataSource.read();
                    ResetForm();
                    cargarCursosDGAC();
                }
                $("#btnNewCursos").prop("disabled", false);

                desbloqObject();
            }
        });

        /*
        var T_GENM_CAPACITACION_PERSONAL = {
            XID_CAPACITACION_PERSONAL: $("#XID_CAPACITACION_PERSONAL").val().trim(),
            XID_TRABAJADOR: $("#XID_TRABAJADOR").val().trim(),
            XID_ANO: $("#XID_ANO").data("kendoComboBox").value(),
            XID_MES: $("#XID_MES").data("kendoComboBox").value(),
            XID_ESFERA_INSTRUCCION: $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").value(),
            XID_CURSO: $("#XID_CURSO").data("kendoComboBox").value(),
            XID_INSTITUCION: $("#XID_INSTITUCION").data("kendoComboBox").value(),
            HORAS: $("#HORAS").val().trim(),
            MINUTOS: $("#MINUTOS").val().trim(),
            XID_CIUDAD: $("#XID_CIUDAD").data("kendoComboBox").value()
        }

        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/CapacitacionPersonal/SaveCursos',
            type: 'POST',
            data: JSON.stringify({ objCursos: T_GENM_CAPACITACION_PERSONAL }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                
                if (!data.rpta) {
                    errorAddModelo("divErrorCursos", "ulListaErrorCursos", data.errores);
                } else {
                    $('#gridCursosDGAC').data('kendoGrid').dataSource.read();
                    $('#gridCursosDGAC').data('kendoGrid').refresh();
                    ResetForm();
                    $("#divErrorCursos").hide();
                    cargarCursosDGAC();
                }

                desbloqObject();

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);

            desbloqObject();
        });
        */
    }

}

function validaCursos() {    
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");
    var FechaOficio = isDate($("#FECHA_OFICIO").val());

    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar el año" }] })
    }

    if ($("#XID_MES").data("kendoComboBox").value() == null || $("#XID_MES").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_MES_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_MES": [{ ErrorMessage: "Debe seleccionar el mes" }] })
    }

    if ($("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").value() == null || $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ESFERA_INSTRUCCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ESFERA_INSTRUCCION": [{ ErrorMessage: "Debe seleccionar la instrucción" }] })
    }

    if ($("#XID_CURSO").data("kendoComboBox").value() == null || $("#XID_CURSO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_CURSO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CURSO": [{ ErrorMessage: "Debe seleccionar el curso" }] })
    }

    if ($("#XID_INSTITUCION").data("kendoComboBox").value() == null || $("#XID_INSTITUCION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_INSTITUCION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_INSTITUCION": [{ ErrorMessage: "Debe seleccionar la institución" }] })
    }

    if ($("#HORAS").val().trim() == "") {
        flg = false;
        objData.push({ "HORAS": [{ ErrorMessage: "Debe ingresar la hora" }] })
    }

    if ($("#MINUTOS").val().trim() == "") {
        flg = false;
        objData.push({ "MINUTOS": [{ ErrorMessage: "Debe ingresar el minuto" }] })
    }

    if ($("#XID_CIUDAD").data("kendoComboBox").value() == null || $("#XID_CIUDAD").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_CIUDAD_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CIUDAD": [{ ErrorMessage: "Debe seleccionar la ciudad" }] })
    }
    
    if (flg) {
        $("#divErrorCursos").hide();

    }
    else {
        $("#divErrorCursos").html('<strong>No se puede grabar</strong><ul id="ulListaErrorCursos"></ul>');
        errorAddJS("divErrorCursos", "ulListaErrorCursos", objData)
    }

    return flg;
}

function ResetForm() {
    $("#XID_ANO").data("kendoComboBox").value("");
    $("#XID_MES").data("kendoComboBox").value("");
    $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").value("");
    $("#XID_CURSO").data("kendoComboBox").value("");
    $("#XID_INSTITUCION").data("kendoComboBox").value("");
    $("#XID_CIUDAD").data("kendoComboBox").value("");
    $("#HORAS").val(0);
    $("#MINUTOS").val(0);
    $("#XID_CAPACITACION_PERSONAL").val("");
    $("#btnCancelChanges").hide();
    $("#btnSaveChanges").show();
    document.getElementById("DOCUMENTO_ADJUNTO").value = null;


    $("#XID_ANO").data("kendoComboBox").enable(true);
    $("#XID_MES").data("kendoComboBox").enable(true);
    $("#XID_CURSO").data("kendoComboBox").enable(true);
    $("#XID_ESFERA_INSTRUCCION").data("kendoComboBox").enable(true);
    $("#XID_INSTITUCION").data("kendoComboBox").enable(true);
    $("#XID_CIUDAD").data("kendoComboBox").enable(true);
    $("#HORAS").removeAttr("disabled");
    $("#MINUTOS").removeAttr("disabled");
}

function RegistrarInstruccion() {
    
    
    var url = "/EsferaInstruccion/EsferaInstruccion";
    var seccionModal = ".seccionModal2";
    var seccionContenedor = ".contenedor2";
    
    var divModal = "";
    var divContenedor = "";

    seccionModal = ($.trim(divModal).length > 0) ? "#" + divModal : seccionModal;
    seccionContenedor = ($.trim(divContenedor).length > 0) ? "#" + divContenedor : seccionContenedor;

    $.ajax({
        url: url + '?Index=' +" " + '&Flag='+ false,
        beforeSend: function () {
            bloquoteModal();
        },
        success: function (data) {
            desbloqModal();
            $(seccionModal).html(data);
            $(seccionContenedor).modal('show');
        },
        error: function (xhr, ajaxOptions, thrownError) {
            console.log(xhr.status);
            console.log(xhr.responseText);
            console.log(thrownError);
        }
    });
}

