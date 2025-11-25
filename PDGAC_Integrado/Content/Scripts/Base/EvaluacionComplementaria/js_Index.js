$(document).ready(function () {
    var d = new Date();
    var n = d.getMonth();
    console.log(n+1);
    var aaaa = $("#o_T_GENM_PROGRAMACION_IDE_DESC_ANIO").val();
    var mm = n + 1;
    var dia = $("#o_T_GENM_PROGRAMACION_IDE_DIA_PROGRAMACION").val();
    console.log(aaaa);
    console.log(mm);
    console.log(dia);

    var today = new Date();
    var year = today.getFullYear();
    var month = today.getMonth() + 1;
    var yearMonth = year + '' + (month < 10 ? '0' : '') + month;
    console.log(today);
    console.log(year);
    console.log(parseInt(aaaa));
    console.log(parseInt(year));


    $('#file_archivo').fileinput({
        language: 'es',
        showUpload: false,
        maxFileSize: 5242880,
        maxFileCount: 4,
        showPreview: false,
        browseLabel: '',
        removeLabel: '',        
        allowedFileExtensions: ['pdf', 'docx', 'doc', 'jpg', 'jpeg', 'png'],
    });

    $("#FECHA_INSPECCION").css("width", "100%").kendoDatePicker({
        min: parseInt(aaaa) == parseInt(year) ? new Date(parseInt(year), 0, 1) : new Date(parseInt(aaaa), 0, 1),        
        max: parseInt(aaaa) == parseInt(year) ? new Date(year, parseInt(mm) - 1, parseInt(dia)) : new Date(parseInt(aaaa), 11, 31),        
        change: function (e) {
            var dt = e.sender;
            var value = dt.value();
            //console.log(value);
            if (value === null) {
                value = kendo.parseDate(dt.element.val(), dt.options.parseFormats);
            }

            if (value < dt.min()) {
                dt.value(dt.min());
            } else if (value > dt.max()) {
                dt.value(dt.max());
            }
        }
    });

    $("#ID_TIPO_EVALUACION").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($("#ID_TIPO_EVALUACION").data("kendoComboBox").value() == $('#V_TIPO_CHEQUEO').val())
                {
                    $("#divOrigen").show();
                    $("#divDestino").show();
                }
                else
                {
                    $("#divOrigen").show();
                    $("#divDestino").hide();
                }
            }
        }
    });

    //$("#ID_TIPO_CHEQUEO").kendoComboBox({
    //    placeholder: "[SELECCIONE]",
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function () {
    //        var cmb = this;
    //        // selectedIndex of -1 indicates custom value
    //        if (cmb.selectedIndex < 0) {
    //            cmb.value('');
    //        }
    //    }
    //});

    $("#ID_AERODROMO_ORIGEN").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_AERODROMO_FIN").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });
    
    $("#XID_AERONAVE_PA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#divErrorDatosAeronave").hide();
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                LimpiarMatricula();
                if ($.trim($("#XID_AERONAVE_PA").data("kendoComboBox").value()) != "" && $("#XID_AERONAVE_PA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/EvaluacionComplementaria/ListarMatricula",
                        data: {
                            Index: $("#XID_AERONAVE_PA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            //console.log(data);
                            $('#o_GENM_INSPECCION_AERONAVE_FLG_RESULT').val(data.dato.FLAG_RESULT);
                            if (!data.dato.FLAG_RESULT) {

                                $('#MATRICULA').val(data.dato.MATRICULA);
                                $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                                $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                                $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                                $('#DESC_MODELO').val(data.dato.XDESMODELO);
                                $('#XID_TIPO_AERONAVE_PA').val(data.dato.XTIPO_AERONAVE_PA);
                                $('#DESC_TIPO_AERONAVE').val(data.dato.DESC_TIPO_AERONAVE);
                                $('#PESO_VACIO').val(data.dato.PESO_VACIO);
                                $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                                $('#XFECHA_CERTIFICADO').val(data.dato.XFECHA_CERTIFICADO);
                                $('#FLG_VENCIDO_AERONAVE').val('0');
                                errorAddMessage("divErrorDatosAeronave", "ulListaErrorDatosAeronave", data.dato.MESSAGE);

                            }

                            else {
                                //$('#XID_AERONAVE_PA').val(data.dato.XAERONAVE_PA);
                                $('#MATRICULA').val(data.dato.MATRICULA);
                                $('#XID_FABRICANTE_PA').val(data.dato.XFABRICANTE_PA);
                                $('#DESC_FABRICANTE').val(data.dato.XFABRIMODEL);
                                $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                                $('#DESC_MODELO').val(data.dato.XDESMODELO);
                                $('#XID_TIPO_AERONAVE_PA').val(data.dato.XTIPO_AERONAVE_PA);
                                $('#DESC_TIPO_AERONAVE').val(data.dato.DESC_TIPO_AERONAVE);
                                $('#PESO_VACIO').val(data.dato.PESO_VACIO);
                                $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                                $('#XFECHA_CERTIFICADO').val(data.dato.XFECHA_CERTIFICADO);
                                $('#FLG_VENCIDO_AERONAVE').val('1');
                            }

                            desbloqObject();

                        }
                    });
                }
            }
        }
    });

    $("#XID_TIPO_LICENCIA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

            LimpiarPersonalAeronautico();
            $("#NRO_LICENCIA").val('');
            $("#btnAddPersonal").toggleDisable();

        }
    });

    $("#ID_DIMENSION_IDE").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if ($.trim($("#ID_DIMENSION_IDE").data("kendoComboBox").value()) != "" && $("#ID_DIMENSION_IDE").data("kendoComboBox").value() != null)
                {
                    $.ajax({
                        datatype: 'json',
                        url: '/EvaluacionComplementaria/GetSubDimensionIDE',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Lista_Verificacion: $("#o_T_GENM_PROGRAMACION_IDE_ID_LISTA_VERIFICACION_DSA").val(),
                            Id_Dimension: $.trim($("#ID_DIMENSION_IDE").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorResultado", "ulListaResultado", data.errores);
                            } else {

                                var l_T_MAE_SUBDIMENSION = data.data;

                                var lObjetoSubDimension = [];
                                var multiselectSubDimension = $("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect");
                                multiselectSubDimension.setDataSource(lObjetoSubDimension);
                                multiselectSubDimension.value([]);

                                var lObjeto = [];
                                //lObjeto.push({
                                //    value: "",
                                //    text: ""
                                //});
                                $.each(l_T_MAE_SUBDIMENSION, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_CONTENIDO_LISTA_DSA,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {
                    var lObjetoSubDimension = [];
                    var multiselectSubDimension = $("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect");
                    multiselectSubDimension.setDataSource(lObjetoSubDimension);
                    multiselectSubDimension.value([]);
                }
            }
        }
    });

    //$("#ID_SUBDIMENSION_IDE").kendoComboBox({
    //    placeholder: "[SELECCIONE]",
    //    dataTextField: "text",
    //    dataValueField: "value",
    //    filter: "contains",
    //    change: function () {
    //        var cmb = this;
    //        // selectedIndex of -1 indicates custom value
    //        if (cmb.selectedIndex < 0) {
    //            cmb.value('');
    //        }

    //    }
    //});

    $("#l_T_Genm_SubDimension_Ide_Id").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);


            }

        }
    });

    $("#ID_RESULTADO_LISTA_DSA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            // selectedIndex of -1 indicates custom value
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    //Cargar Grillas
    //loadPersonalAeronautico();
    loadEvaluacionResultado();
    //Botones Click
    
    $("#btnSearchPersonal").click(function () {
        _GetInfoPersonal();
    });

    $('#NRO_LICENCIA').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoPersonal();
        }
    });

    $("#btnAddPersonal").click(function () {
        AddPersonal();
    });

    //Deshabilitar botones
    $("#btnAddPersonal").toggleDisable();

    $("#gridPersonalAeronautico").on("click", ".k-grid-EliminarPersonal", function (e) {
        e.preventDefault();
        var grid = $("#gridPersonalAeronautico").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar al personal aeronautico " + dataItem.NOMBRES_EVAL + " " + dataItem.APELLIDO_PATERNO_EVAL + " " + dataItem.APELLIDO_MATERNO_EVAL + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    $("#btnAddResultado").click(function () {
        AddResultado();
    });

    $("#gridDatosResultado").on("click", ".k-grid-EliminarResultado", function (e) {
        e.preventDefault();
        var grid = $("#gridDatosResultado").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar el resultado " + dataItem.DESC_DIMENSION + " - " + dataItem.DESC_SUBDIMENSION + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

                var total = grid.dataSource.view().length;
                //console.log(total);
                if (total == 0) {
                    $("#divSad").hide();
                    $("#divSmile").hide();
                    $("#FLG_SATISFACTORIA").val(1);
                }else{
                    Calificar();
                }
                
            }
        });

    });

    $("#btnSaveEvaluacion").click(function () {
        if (validaDatosGenerales()) {
            if (validaDatosAeronave()) {
                SaveEvaluacion();
            }
        }        
    });

    $("#btnCancelEvaluacion").bind("click", function () {
        cancelBack();
    });

    $("#btnRegresarEvaluacion").bind("click", function () {
        comeBack();
    });

    if ($("#XID_EVALUACION_COMPLEMENTARIA").val().trim() != "") {

        if ($("#ID_TIPO_EVALUACION").data("kendoComboBox").value() == $('#V_TIPO_CHEQUEO').val()) {
            $("#divOrigen").show();
            $("#divDestino").show();
        }
        else {
            $("#divOrigen").show();
            $("#divDestino").hide();
        }

    }

});

function LimpiarMatricula() {
    //$("#XID_AERONAVE_PA").val('');
    $("#MATRICULA").val('');
    $("#XID_FABRICANTE_PA").val('');
    $("#DESC_FABRICANTE").val('');
    $("#XID_MODELO_PA").val('');
    $("#DESC_MODELO").val('');
    $("#XID_TIPO_AERONAVE_PA").val('');
    $("#DESC_TIPO_AERONAVE").val('');
    $("#PESO_VACIO").val('');
    $("#NRO_SERIE").val('');
    $("#XFECHA_CERTIFICADO").val('');
    $("#o_T_GENM_AERONAVE_EVALUACION_FLG_RESULT").val('');
    $("#NRO_VUELO").val('');
}

function AddPersonal() {
    
    var gridPersonal = $("#gridPersonalAeronautico").data("kendoGrid").dataSource.data();
    var flg = true;


    $.each(gridPersonal, function (index, item) {
        if ($.trim(item.XID_LICENCIA) == $.trim($("#XID_LICENCIA").val())) {
            bootbox.alert("El personal aeronautico ya esta agregado");
            flg = false;
            return false;
        }
    })


    if (flg) {
        $("#gridPersonalAeronautico")
                    .data("kendoGrid")
                    .dataSource
                    .insert({
                        XID_EVALUADOR_LICENCIA: "",
                        XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val(),
                        XID_LICENCIA: $("#XID_LICENCIA").val(),
                        NOMBRES_EVAL: $("#NOMBRES_EVAL").val(),
                        APELLIDO_PATERNO_EVAL: $.trim($("#APELLIDO_PATERNO_EVAL").val()),
                        APELLIDO_MATERNO_EVAL: $.trim($("#APELLIDO_MATERNO_EVAL").val()),
                        XID_NACIONALIDAD: $.trim($("#XID_NACIONALIDAD").val()),
                        DESC_NACIONALIDAD: $.trim($("#DESC_NACIONALIDAD").val()),
                        XID_TIPO_FUNCION: $.trim($("#XID_TIPO_FUNCION").val()),
                        DESC_TIPO_FUNCION: $.trim($("#DESC_TIPO_FUNCION").val()),
                        XID_TIPO_LICENCIA: $.trim($("#XID_TIPO_LICENCIA").data("kendoComboBox").value()),
                        DESC_TIPO_LICENCIA: $.trim($("#XID_TIPO_LICENCIA").data("kendoComboBox").text()),
                        NRO_LICENCIA: $.trim($("#NRO_LICENCIA").val()),
                        XFECHA_APTO_MEDICO: $.trim($("#XFECHA_APTO_MEDICO").val()),
                        FLG_VENCIDO_TRIPULANTE: $("#FLG_VENCIDO_TRIPULANTE").val()
                    });
        LimpiarPersonalAeronautico();
        $("#XID_TIPO_LICENCIA").data("kendoComboBox").value("");
        $("#NRO_LICENCIA").val("");
        $("#divErrorDatosTripulante").hide();
        $("#btnAddPersonal").toggleDisable();

    }
}

function LimpiarPersonalAeronautico() {
    $("#XID_PERSONAL_AERONAUTICO").val('');
    $("#XID_LICENCIA").val('');


    $("#NOMBRES_EVAL").val('');
    $("#APELLIDO_PATERNO_EVAL").val('');
    $("#APELLIDO_MATERNO_EVAL").val('');
    $("#XID_NACIONALIDAD").val('');
    $("#DESC_NACIONALIDAD").val('');
    $("#XID_TIPO_FUNCION").val('');
    $("#DESC_TIPO_FUNCION").val('');
    $("#o_T_GENM_EVALUADOR_LICENCIA_FLG_RESULT").val('');
    $("#XFECHA_APTO_MEDICO").val('');
    $("#FLG_VENCIDO_TRIPULANTE").val('');
}

function _GetInfoPersonal() {
    if (ValidaInfoPersonal()) {
        LimpiarPersonalAeronautico();
        $.ajax({
            dataType: "json",
            url: "/EvaluacionComplementaria/GetDatosPersonal",
            data: {
                XID_TIPO_LICENCIA: $("#XID_TIPO_LICENCIA").val(),
                NUMERO_LICENCIA: $("#NRO_LICENCIA").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                $('#o_T_GENM_PROGRAMACION_IDE_FLG_RESULT').val(data.dato.FLAG_RESULT);
                if (!data.dato.FLAG_ACCESO) {
                    $("#btnAddPersonal").toggleDisable();
                    errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                }
                else {
                    if (!data.dato.FLAG_RESULT) {

                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES_EVAL').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO_EVAL').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO_EVAL').val(data.dato.APELLIDO_MATERNO);
                        $("#XID_NACIONALIDAD").val(data.dato.XID_NACIONALIDAD);
                        $("#DESC_NACIONALIDAD").val(data.dato.DESC_NACIONALIDAD);
                        $("#XID_TIPO_FUNCION").val(data.dato.o_Genm_Licencia.XID_TIPO_FUNCION);
                        $('#DESC_TIPO_FUNCION').val(data.dato.o_Genm_Licencia.DESC_TIPO_FUNCION);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);
                        $("#btnAddPersonal").toggleEnable();
                        $('#FLG_VENCIDO_TRIPULANTE').val('0');
                        errorAddMessage("divErrorDatosTripulante", "ulListaErrorDatosTripulante", data.dato.MESSAGE);
                    }
                    else {
                        $("#XID_PERSONAL_AERONAUTICO").val(data.dato.XID_PERSONAL_AERONAUTICO);
                        $("#XID_LICENCIA").val(data.dato.o_Genm_Licencia.XID_LICENCIA);
                        $('#NOMBRES_EVAL').val(data.dato.NOMBRES);
                        $('#APELLIDO_PATERNO_EVAL').val(data.dato.APELLIDO_PATERNO);
                        $('#APELLIDO_MATERNO_EVAL').val(data.dato.APELLIDO_MATERNO);
                        $("#XID_NACIONALIDAD").val(data.dato.XID_NACIONALIDAD);
                        $("#DESC_NACIONALIDAD").val(data.dato.DESC_NACIONALIDAD);
                        $("#XID_TIPO_FUNCION").val(data.dato.o_Genm_Licencia.XID_TIPO_FUNCION);
                        $('#DESC_TIPO_FUNCION').val(data.dato.o_Genm_Licencia.DESC_TIPO_FUNCION);
                        $('#XFECHA_APTO_MEDICO').val(data.dato.XFECHA_APTO_MEDICO);
                        $('#FLG_VENCIDO_TRIPULANTE').val('1');
                        $("#btnAddPersonal").toggleEnable();
                    }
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

function ValidaInfoPersonal() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == null || $("#XID_TIPO_LICENCIA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_LICENCIA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_LICENCIA": [{ ErrorMessage: "Debe seleccionar un tipo de licencia" }] })
    }
    if ($("#NRO_LICENCIA").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_LICENCIA": [{ ErrorMessage: "Debe ingresar el número de licencia" }] })
    }

    if (flg) {
        $("#divErrorDatosTripulante").hide();
    }
    else {
        $("#divErrorDatosTripulante").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosTripulante"></ul>');
        errorAddJS("divErrorDatosTripulante", "ulListaErrorDatosTripulante", objData)
    }

    return flg;
}

function loadPersonalAeronautico() {

    $("#gridPersonalAeronautico").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EvaluacionComplementaria/ListarInspPersonal",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_EVALUACION_COMPLEMENTARIA').val() });
            }
        },
        schema: {
            data: "l_TRIPULANTE",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_EVALUADOR_LICENCIA: { type: "string" },
                    XID_PERSONAL_AERONAUTICO: { type: "string" },
                    XID_LICENCIA: { type: "string" },
                    XID_TIPO_LICENCIA: { type: "string" },
                    XID_NACIONALIDAD: { type: "string" },
                    XID_TIPO_FUNCION: { type: "string" },
                    NOMBRES_EVAL: { type: "string" },
                    APELLIDO_PATERNO_EVAL: { type: "string" },
                    APELLIDO_MATERNO_EVAL: { type: "string" },
                    DESC_TIPO_LICENCIA: { type: "string" },
                    NRO_LICENCIA: { type: "string" },
                    DESC_NACIONALIDAD: { type: "string" },
                    DESC_TIPO_FUNCION: { type: "string" },
                    FLG_VENCIDO_TRIPULANTE: { type: "string" }
                }
            }
        }

    });



    var grid = $("#gridPersonalAeronautico").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_EVALUADOR_LICENCIA",
                title: "XID_EVALUADOR_LICENCIA",
                hidden: true
            }, {
                field: "XID_PERSONAL_AERONAUTICO",
                title: "XID_PERSONAL_AERONAUTICO",
                hidden: true
            }, {
                field: "XID_LICENCIA",
                title: "XID_CARPETA_COMPARTIDA",
                hidden: true
            }, {
                field: "XID_TIPO_LICENCIA",
                title: "XID_TIPO_LICENCIA",
                hidden: true
            }, {
                field: "XID_NACIONALIDAD",
                title: "XID_NACIONALIDAD",
                hidden: true
            }, {
                field: "XID_TIPO_FUNCION",
                title: "XID_TIPO_FUNCION",
                hidden: true
            }, {
                field: "NOMBRES_EVAL",
                title: "NOMBRES",
                flex: 1
            }, {
                field: "APELLIDO_PATERNO_EVAL",
                title: "APELLIDO PATERNO",
                flex: 1
            }, {
                field: "APELLIDO_MATERNO_EVAL",
                title: "APELLIDO MATERNO",
                flex: 1
            }, {
                field: "DESC_TIPO_LICENCIA",
                title: "TIPO LICENCIA",
                flex: 1
            }, {
                field: "NRO_LICENCIA",
                title: "NRO LICENCIA",
                flex: 1
            }, {
                field: "DESC_NACIONALIDAD",
                title: "NACIONALIDAD",
                flex: 1
            }, {
                field: "DESC_TIPO_FUNCION",
                title: "TIPO FUNCION",
                flex: 1
            }, {
                field: "FLG_VENCIDO_TRIPULANTE",
                title: "APTO MÉDICO",
                template: "# if (FLG_VENCIDO_TRIPULANTE == 0) {# <div align=center style='color:red' >#: 'VENCIDO' #</div> # } else {# <div align=center >#: 'VIGENTE' #</div> #}  #",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarPersonal' data-toggle='tooltip' data-placement='bottom' title='Eliminar Personal'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function loadEvaluacionResultado() {

    $("#gridDatosResultado").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/EvaluacionComplementaria/ListarEvaluacionResultado",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_EVALUACION_COMPLEMENTARIA').val() });
            }
        },
        schema: {
            data: "l_EVALUACION_RESULTADO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_EVALUACION_RESULTADO: { type: "string" },
                    ID_LISTA_VERIFICACION_DSA: { type: "string" },
                    ID_DIMENSION_IDE: { type: "string" },
                    DESC_DIMENSION: { type: "string" },
                    ID_SUBDIMENSION_IDE: { type: "string" },
                    DESC_SUBDIMENSION: { type: "string" },
                    ID_RESULTADO_LISTA_DSA: { type: "string" },
                    DESC_RESULTADO: { type: "string" },
                    OBSERVACION: { type: "string" }
                }
            }
        }

    });



    var grid = $("#gridDatosResultado").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_EVALUACION_RESULTADO",
                title: "XID_EVALUACION_RESULTADO",
                hidden: true
            }, {
                field: "ID_LISTA_VERIFICACION_DSA",
                title: "ID_LISTA_VERIFICACION_DSA",
                hidden: true
            }, {
                field: "ID_DIMENSION_IDE",
                title: "ID_DIMENSION_IDE",
                hidden: true
            }, {
                field: "DESC_DIMENSION",
                title: "DIMENSION",
                flex: 1
            }, {
                field: "ID_SUBDIMENSION_IDE",
                title: "ID_SUBDIMENSION_IDE",
                hidden: true
            }, {
                field: "DESC_SUBDIMENSION",
                title: "SUB DIMENSION",
                flex: 1
            }, {
                field: "ID_RESULTADO_LISTA_DSA",
                title: "ID_RESULTADO_LISTA_DSA",
                hidden: true
            }, {
                field: "DESC_RESULTADO",
                title: "RESULTADO",
                flex: 1
            }, {
                field: "OBSERVACION",
                title: "OBSERVACION",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarResultado' data-toggle='tooltip' data-placement='bottom' title='Eliminar Resultado'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function AddResultado() {
    if (ValidaResultado()) {
        var gridResultado = $("#gridDatosResultado").data("kendoGrid").dataSource.data();
        var flg = true;
                
        var dataSubdimension = $("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect").dataItems();
        console.log(dataSubdimension);

        $.each(gridResultado, function (index, item) {
            $.each(dataSubdimension, function (index2, item2) {
                console.log(item.ID_SUBDIMENSION_IDE);
                console.log(item2.value);
                if ($.trim(item.ID_SUBDIMENSION_IDE) == $.trim(item2.value)) {
                    flg = false;                    
                }
            });

        });
            
        if (flg) {
            $.each(dataSubdimension, function (index, item) {

                $("#gridDatosResultado")
                            .data("kendoGrid")
                            .dataSource
                            .insert({
                                XID_EVALUACION_RESULTADO: "",
                                ID_LISTA_VERIFICACION_DSA: $("#o_T_GENM_PROGRAMACION_IDE_ID_LISTA_VERIFICACION_DSA").val(),
                                ID_DIMENSION_IDE: $.trim($("#ID_DIMENSION_IDE").data("kendoComboBox").value()),
                                DESC_DIMENSION: $.trim($("#ID_DIMENSION_IDE").data("kendoComboBox").text()),
                                ID_SUBDIMENSION_IDE: item.value,
                                DESC_SUBDIMENSION: item.text,
                                ID_RESULTADO_LISTA_DSA: $.trim($("input[name='inlineRadioOptions']:checked").val()),
                                DESC_RESULTADO: $.trim($("input[name='inlineRadioOptions']:checked").attr("data-text")),
                                OBSERVACION: $.trim($("#OBSERVACION").val())
                            });



            });

            LimpiarResultado();            
            $("#divErrorDatosLista").hide();

            Calificar();
        }
        else
        {
            bootbox.alert("El resultado seleccionado ya esta agregado");
            flg = false;
            return false;
        }
        
    }
}

function ValidaResultado() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#ID_DIMENSION_IDE").data("kendoComboBox").value() == null || $("#ID_DIMENSION_IDE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_DIMENSION_IDE_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_DIMENSION_IDE": [{ ErrorMessage: "Debe seleccionar la dimensión" }] })
    }
    if ($("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect").value() == null || $("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="l_T_Genm_SubDimension_Ide_Id_taglist l_T_Genm_SubDimension_Ide_Id_listbox"]').parent("div").addClass("valError");
        objData.push({ "l_T_Genm_SubDimension_Ide_Id": [{ ErrorMessage: "Debe seleccionar la subdimensión" }] })
    }
    if ($.trim($("input[name='inlineRadioOptions']:checked").val()) == null || $.trim($("input[name='inlineRadioOptions']:checked").val()) == "") {
        flg = false;
        objData.push({ "ID_RESULTADO_LISTA_DSA": [{ ErrorMessage: "Debe seleccionar un resultado" }] })
    } else {
        if ($.trim($("input[name='inlineRadioOptions']:checked").val()) == 2 || $.trim($("input[name='inlineRadioOptions']:checked").val()) == 3)
        {
            if ($("#OBSERVACION").val().trim() == "") {
                flg = false;
                objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una observación" }] })
            }
        }
    }
    

    

    if (flg) {
        $("#divErrorDatosLista").hide();
    }
    else {        
        $("#divErrorDatosLista").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosLista"></ul>');
        errorAddJS("divErrorDatosLista", "ulListaErrorDatosLista", objData)
    }

    return flg;

}

function LimpiarResultado() {    
    $("#ID_DIMENSION_IDE").data("kendoComboBox").value('')
    $("#l_T_Genm_SubDimension_Ide_Id").data("kendoMultiSelect").value('')
    //$("#ID_RESULTADO_LISTA_DSA").data("kendoComboBox").value('')
    $("#OBSERVACION").val('');
}

function SaveEvaluacion() {

    //if (ValidaResultado()) {

    var formData = new FormData();

    //Evaluacion
    var T_GENM_EVALUACION_COMPLEMENTARIA = {
        XID_EVALUACION_COMPLEMENTARIA: $("#XID_EVALUACION_COMPLEMENTARIA").val(),
        ID_PROGRAMACION_IDE: $("#o_T_GENM_PROGRAMACION_IDE_ID_PROGRAMACION_IDE").val(),
        DESC_RAZON_SOCIAL: $("#DESC_RAZON_SOCIAL").val(),
        FECHA_INSPECCION: $("#FECHA_INSPECCION").data("kendoDatePicker").value(),
        ID_TIPO_EVALUACION: $("#ID_TIPO_EVALUACION").val(),
        ID_TIPO_CHEQUEO: $("#o_T_GENM_PROGRAMACION_IDE_ID_TIPO_CHEQUEO").val(),
        ID_AERODROMO_ORIGEN: $("#ID_AERODROMO_ORIGEN").val(),
        ID_AERODROMO_FIN: $("#ID_AERODROMO_FIN").val() == "" ? "0" : $("#ID_AERODROMO_FIN").val(),
        OBSERVACION_EVALUACION: $("#OBSERVACION_EVALUACION").val(),
        FLG_SATISFACTORIA: $("#FLG_SATISFACTORIA").val(),
        DESC_TIPO_EVALUACION: $.trim($("#ID_TIPO_EVALUACION").data("kendoComboBox").text())
    }
    console.log(T_GENM_EVALUACION_COMPLEMENTARIA);

    //Aeronave
    var T_GENM_AERONAVE_EVALUACION = {
        XID_AERONAVE_EVALUACION: $("#XID_AERONAVE_EVALUACION").val(),
        XID_EVALUACION_COMPLEMENTARIA: $("#XID_EVALUACION_COMPLEMENTARIA").val(),
        MATRICULA: $("#MATRICULA").val(),
        XID_AERONAVE_PA: $("#XID_AERONAVE_PA").val(),
        NRO_SERIE: $("#NRO_SERIE").val(),
        XID_FABRICANTE_PA: $("#XID_FABRICANTE_PA").val(),
        XID_MODELO_PA: $("#XID_MODELO_PA").val(),
        XID_TIPO_AERONAVE_PA: $("#XID_TIPO_AERONAVE_PA").val(),
        DESC_FABRICANTE: $("#DESC_FABRICANTE").val(),
        DESC_MODELO: $("#DESC_MODELO").val(),
        DESC_TIPO_AERONAVE: $("#DESC_TIPO_AERONAVE").val(),
        NRO_VUELO: $("#NRO_VUELO").val(),
        XFECHA_CERTIFICADO: $("#XFECHA_CERTIFICADO").val(),
        FLG_VENCIDO_AERONAVE: $("#FLG_VENCIDO_AERONAVE").val()
    }
    console.log(T_GENM_AERONAVE_EVALUACION);

    //Grid Personal Aeronautico
    var l_Personal_Aeronautico = [];
    var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid");
    if (gridPersonal_Aeronautico != null) {

        var gridPersonal_Aeronautico = $("#gridPersonalAeronautico").data("kendoGrid").dataSource.data();
        $.each(gridPersonal_Aeronautico, function (index, item) {
            var objPersonalAeronautico = {
                XID_EVALUADOR_LICENCIA: item.XID_EVALUADOR_LICENCIA,
                XID_EVALUACION_COMPLEMENTARIA: $("#XID_EVALUACION_COMPLEMENTARIA").val(),
                XID_PERSONAL_AERONAUTICO: item.XID_PERSONAL_AERONAUTICO,
                XID_LICENCIA: item.XID_LICENCIA,
                NOMBRES_EVAL: item.NOMBRES_EVAL,
                APELLIDO_PATERNO_EVAL: item.APELLIDO_PATERNO_EVAL,
                APELLIDO_MATERNO_EVAL: item.APELLIDO_MATERNO_EVAL,
                XID_NACIONALIDAD: item.XID_NACIONALIDAD,
                DESC_NACIONALIDAD: item.DESC_NACIONALIDAD,
                XID_TIPO_FUNCION: item.XID_TIPO_FUNCION,
                DESC_TIPO_FUNCION: item.DESC_TIPO_FUNCION,
                XID_TIPO_LICENCIA: item.XID_TIPO_LICENCIA,
                DESC_TIPO_LICENCIA: item.DESC_TIPO_LICENCIA,
                NRO_LICENCIA: item.NRO_LICENCIA,
                XFECHA_APTO_MEDICO: item.XFECHA_APTO_MEDICO,
                FLG_VENCIDO_TRIPULANTE: item.FLG_VENCIDO_TRIPULANTE
            }
            l_Personal_Aeronautico.push(objPersonalAeronautico);
        });
    }
    console.log(l_Personal_Aeronautico);

    //Grid Evaluacion Resultado
    var l_Evaluacion_Resultado = [];
    var gridEvaluacion_Resultado = $("#gridDatosResultado").data("kendoGrid");
    if (gridEvaluacion_Resultado != null) {

        var gridEvaluacion_Resultado = $("#gridDatosResultado").data("kendoGrid").dataSource.data();
        $.each(gridEvaluacion_Resultado, function (index, item) {
            var objEvaluacionResultado = {
                XID_EVALUACION_RESULTADO: item.XID_EVALUACION_RESULTADO,
                XID_EVALUACION_COMPLEMENTARIA: $("#XID_EVALUACION_COMPLEMENTARIA").val(),
                ID_LISTA_VERIFICACION_DSA: $("#o_T_GENM_PROGRAMACION_IDE_ID_LISTA_VERIFICACION_DSA").val(),
                ID_DIMENSION_IDE: item.ID_DIMENSION_IDE,
                ID_SUBDIMENSION_IDE: item.ID_SUBDIMENSION_IDE,
                ID_RESULTADO_LISTA_DSA: item.ID_RESULTADO_LISTA_DSA,
                OBSERVACION: item.OBSERVACION,
                DESC_DIMENSION: item.DESC_DIMENSION,
                DESC_SUBDIMENSION: item.DESC_SUBDIMENSION,
                DESC_RESULTADO: item.DESC_RESULTADO
            }
            l_Evaluacion_Resultado.push(objEvaluacionResultado);
        });
    }
    console.log(l_Evaluacion_Resultado);

    var lPersonal_Aeronautico = JSON.stringify(l_Personal_Aeronautico);
    var lEvaluacion_Resultado = JSON.stringify(l_Evaluacion_Resultado);
    var oAeronave_Evaluacion = JSON.stringify(T_GENM_AERONAVE_EVALUACION);
    var oEvaluacion_Complementaria = JSON.stringify(T_GENM_EVALUACION_COMPLEMENTARIA);
        
    formData.append("oEvaluacion_Complementaria", oEvaluacion_Complementaria);
    formData.append("oAeronave_Evaluacion", oAeronave_Evaluacion);
    formData.append("lPersonal_Aeronautico", lPersonal_Aeronautico);
    formData.append("lEvaluacion_Resultado", lEvaluacion_Resultado);

    var totalFiles = document.getElementById("file_archivo").files.length;
    console.log(totalFiles);

    for (var i = 0; i < totalFiles; i++) {
        var file = document.getElementById("file_archivo").files[i];        
        formData.append("Documento_Adjunto", file);
    }

    var listaIds = []; 

    $('.clsarchivos').each(function () {
        var id = $(this).attr('data-idx');
        listaIds.push(id);
    });

    formData.append("lArchivo", listaIds);

    $.ajax({
        datatype: 'json',
        url: '/EvaluacionComplementaria/SaveEvaluacion',
        type: 'POST',
        contentType: false,
        processData: false,
        data: formData,
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            if (!data.rpta) {
                errorAddModelo("divErrorRegEvaluacion", "ulListaRegEvaluacion", data.errores);
                desbloqObject();
            } else {
                url = "/EvaluacionComplementaria/Bandeja";
                window.location = url;
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log(err);
        desbloqObject();
    });

    //}
    
}

function Calificar() {
    
    var l_Evaluacion_Resultado = [];
    var gridEvaluacion_Resultado = $("#gridDatosResultado").data("kendoGrid");
    if (gridEvaluacion_Resultado != null) {

        var gridEvaluacion_Resultado = $("#gridDatosResultado").data("kendoGrid").dataSource.data();
        $.each(gridEvaluacion_Resultado, function (index, item) {
            var objEvaluacionResultado = {                
                ID_DIMENSION_IDE: item.ID_DIMENSION_IDE,
                ID_SUBDIMENSION_IDE: item.ID_SUBDIMENSION_IDE,
                ID_RESULTADO_LISTA_DSA: item.ID_RESULTADO_LISTA_DSA                
            }
            l_Evaluacion_Resultado.push(objEvaluacionResultado);
        });
    }
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/EvaluacionComplementaria/EvaluarResultado',
        type: 'POST',
        data: JSON.stringify({
            list_Resultado: l_Evaluacion_Resultado
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            
            if (!data.rpta) {
                errorAddModelo("divErrorRegEvaluacion", "ulListaRegEvaluacion", data.errores);
            } else {

                if (data.data) {
                    $("#divSmile").hide();
                    $("#divSad").show();
                    $("#FLG_SATISFACTORIA").val(0);
                }else{
                    $("#divSad").hide();
                    $("#divSmile").show();
                    $("#FLG_SATISFACTORIA").val(1);
                }              
            }

            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });



}

function descargarArchivo(idx) {
    //console.log(idx);
    var strRuta = "/EvaluacionComplementaria/DownloadArchivo?"
    strRuta += "Index=" + idx;    
    window.open(strRuta);
}


function eliminarArchivo(idx) {

    console.log(idx);

    

    bootbox.confirm("¿Esta seguro que desea eliminar el archivo seleccionado?.", function (res) {
        if (res) {
            $("#archivo-" + idx).remove();
        }
    });
}

function cancelBack() {   
    url = "/EvaluacionComplementaria/Bandeja";
    window.location = url;
}

function comeBack() {
    var Tipo = $("#ID_TIPO").val();    
    console.log(Tipo);
    if (Tipo == 1) {
        url = "/EvaluacionComplementaria/EvaluacionAdmin";
    } else {
        url = "/EvaluacionComplementaria/BandejaAdmin";
    }
    
    window.location = url;
}

function validaDatosGenerales() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var V_Id_Tipo_Chequeo = $('#V_TIPO_CHEQUEO').val();

    if ($("#FECHA_INSPECCION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una fecha valida" }] })
        $("#FECHA_INSPECCION").focus();
    }
    if ($("#ID_TIPO_EVALUACION").data("kendoComboBox").value() == null || $("#ID_TIPO_EVALUACION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_EVALUACION_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_EVALUACION": [{ ErrorMessage: "Debe seleccionar el tipo de evaluacion" }] })
        $("#ID_TIPO_EVALUACION").data("kendoComboBox").focus();
    } else {

        if ($("#ID_TIPO_EVALUACION").data("kendoComboBox").value() == V_Id_Tipo_Chequeo)
        {
            if ($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_AERODROMO_ORIGEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_AERODROMO_ORIGEN": [{ ErrorMessage: "Debe seleccionar el aerodromo origen" }] })
                $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").focus();
            }
            if ($("#ID_AERODROMO_FIN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_FIN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_AERODROMO_FIN_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_AERODROMO_FIN": [{ ErrorMessage: "Debe seleccionar el aerodromo destino" }] })
                $("#ID_AERODROMO_FIN").data("kendoComboBox").focus();
            }
        }
        else
        {
            if ($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="ID_AERODROMO_ORIGEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_AERODROMO_ORIGEN": [{ ErrorMessage: "Debe seleccionar el aerodromo origen" }] })
                $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").focus();
            }
        }
    }

    


    if (flg) {
        $("#divErrorDatosEvaluacion").hide();
    }
    else {
        errorAddJS("divErrorDatosEvaluacion", "ulListaErrorDatosEvaluacion", objData)
    }
    return flg;
}


function validaDatosAeronave() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_AERONAVE_PA").data("kendoComboBox").value() == null || $("#XID_AERONAVE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar la matricula" }] })
        $("#XID_AERONAVE_PA").data("kendoComboBox").focus();
    }
    if ($("#NRO_VUELO").val().trim() == "") {
        flg = false;
        objData.push({ "NRO_VUELO": [{ ErrorMessage: "Debe ingresar el nro de vuelo" }] })
        $("#NRO_VUELO").focus();
    }

    if (flg) {
        $("#divErrorDatosAeronave").hide();
    }
    else {
        errorAddJS("divErrorDatosAeronave", "ulListaErrorDatosAeronave", objData)
    }
    return flg;
}