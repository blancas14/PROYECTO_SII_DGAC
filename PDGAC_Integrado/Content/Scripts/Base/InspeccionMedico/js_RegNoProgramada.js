$(document).ready(function () {

    var inspecion_lista = $("#XID_INSPECCION_MEDICO").val();

    gridDiscrepancias('');

    ConsultaDiscrepancia();

    $('[data-toggle="tooltip"]').tooltip();

    $("#XID_PERSONA_JURIDICA").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#FrmPlanVigilanciaAnual").hide();
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()) != "" && $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/PlanMedico/GiroPersonaJuridica',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", data.errores);
                            } else {
                                $("#divAerodromo").hide();
                                var l_T_Genm_Giro = data.data;
                                $("#XID_GIRO").data("kendoComboBox").value("");
                                $("#XID_GIRO").data("kendoComboBox").text("");
                                $("#XID_GIRO").data("kendoComboBox").setDataSource();

                                var lObjeto = [];
                                lObjeto.push({
                                    value: "",
                                    text: ""
                                });
                                $.each(l_T_Genm_Giro, function (index, value) {
                                    var Objeto = {
                                        value: value.XGIRO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                var multiselect = $("#XID_GIRO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                }

            }
        },
    });

    $("#XID_GIRO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            $("#FrmPlanVigilanciaAnual").hide();
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
            else {
                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        datatype: 'json',
                        url: '/InspeccionMedico/GetAerodromos',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Index: $.trim($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value()),
                            Idx_Giro: $.trim($("#XID_GIRO").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", data.errores);
                            } else {

                                if (data.l_T_Mae_Aerodromo.length > 0) {
                                    $("#divAerodromo").show();
                                    var lObjeto = [];
                                    var multiselect = $("#ID_AERODROMO").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);


                                    $.each(data.l_T_Mae_Aerodromo, function (index, value) {
                                        var Objeto = {
                                            value: value.ID_AERODROMO,
                                            text: value.DESCRIPCION
                                        }
                                        lObjeto.push(Objeto);
                                    });
                                    multiselect = $("#ID_AERODROMO").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);



                                } else {
                                    $("#divAerodromo").hide();
                                    var lObjeto = [];
                                    var multiselect = $("#ID_AERODROMO").data("kendoComboBox");
                                    multiselect.setDataSource(lObjeto);
                                    multiselect.value([]);
                                }

                                var lObjeto = [];
                                var multiselect = $("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);

                                $.each(data.l_T_Mae_Tipo_Inspeccion, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_TIPO_INSPECCION_MEDICO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjeto.push(Objeto);
                                });
                                multiselect = $("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox");
                                multiselect.setDataSource(lObjeto);

                                $("#ID_TIPO_LUGAR_DS").data("kendoComboBox").value('');
                                $("#ID_AERODROMO_INICIO").data("kendoComboBox").value('');
                                $("#ID_TIPO_LUGAR_DS").data("kendoComboBox").enable(true);
                                $("#ID_AERODROMO_INICIO").data("kendoComboBox").enable(true);

                            }
                            desbloqObject();
                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });
                } else {
                    $("#divAerodromo").hide();
                    var lObjeto = [];
                    var multiselect = $("#ID_AERODROMO").data("kendoComboBox");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        },
    });

    $("#ID_TIPO_INSPECCION_MEDICO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#ID_AERODROMO").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {
            var cmb = this;
            //console.log(cmb);
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            } else {
                if (this.value() && this.value().trim().length > 0) {
                    $("#optAerodromoOrdenInspeccion").hide();                    
                    $("#ID_TIPO_LUGAR_DS").data("kendoComboBox").value(883);
                    $("#ID_AERODROMO_INICIO").data("kendoComboBox").value(this.value());
                    $("#optAerodromoOrdenInspeccion").show();
                    $("#ID_TIPO_LUGAR_DS").data("kendoComboBox").enable(false);
                    $("#ID_AERODROMO_INICIO").data("kendoComboBox").enable(false);
                } else {
                    $("#ID_TIPO_LUGAR_DS").data("kendoComboBox").value('');
                    $("#ID_AERODROMO_INICIO").data("kendoComboBox").value('');
                    $("#ID_TIPO_LUGAR_DS").data("kendoComboBox").enable(true);
                    $("#ID_AERODROMO_INICIO").data("kendoComboBox").enable(true);
                }
            }
        }
    });

    var tipo_lugar = $("#ID_TIPO_LUGAR_DS").val();
    //console.log(tipo_lugar);

    if (tipo_lugar == 883) {
        //aerodromo
        $("#optAerodromoOrdenInspeccion").show();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();

        
    }
    else if (tipo_lugar == 902) {
        //ubigeo
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").show();
        $("#optUbigeoNacionalOrdenInspeccion2").show();

        
    }
    else if (tipo_lugar == 901) {
        //helipuerto
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").show();
        $("#optPaisCiudad").hide();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }
    else if (tipo_lugar == 941) {
        //lugar extranjero
        $("#optAerodromoOrdenInspeccion").hide();
        $("#optHelipuertoOrdenInspeccion").hide();
        $("#optPaisCiudad").show();
        $("#optUbigeoNacionalOrdenInspeccion").hide();
        $("#optUbigeoNacionalOrdenInspeccion2").hide();
    }

    var today = new Date();
    
    var aaaa = $("#DESC_ANO").val();
    
    $("#FECHA_INSPECCION").css("width", "100%").kendoDatePicker({
        min: new Date(aaaa, 0, 1),
        max: today,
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

    $("#ID_TIPO_LUGAR_DS").kendoComboBox({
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
                var selected = cmb.value();
                $(".optOrdenInspeccion").css("display", "none");

                switch (selected) {
                    case "883":
                        $("#optAerodromoOrdenInspeccion").css("display", "block");
                        break;
                    case "901":
                        $("#optHelipuertoOrdenInspeccion").css("display", "block");
                        break;
                    case "902":
                        $("#optUbigeoNacionalOrdenInspeccion").css("display", "block");
                        $("#optUbigeoNacionalOrdenInspeccion2").css("display", "block");
                        break;
                    case "941":
                        $("#optPaisCiudad").css("display", "block");
                        break;
                }

            }
        }
    });

    $("#ID_AERODROMO_INICIO").kendoComboBox({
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

    $("#ID_PERSONA_NATURAL").kendoComboBox({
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

    $("#ID_HELIPUERTO_INICIO").kendoComboBox({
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


    $("#XDEPARTAMENTO").kendoComboBox({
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
                if ($.trim($("#XDEPARTAMENTO").data("kendoComboBox").value()) != "" && $("#XDEPARTAMENTO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/ComboProvincia",
                        data: {
                            XDEPARTAMENTO: $("#XDEPARTAMENTO").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var T_GENM_PROVINCIA = data.T_GENM_PROVINCIA;

                                var lObjetoProvincia = [];
                                var multiselectProv = $("#XPROVINCIA").data("kendoComboBox");
                                multiselectProv.setDataSource(lObjetoProvincia);
                                multiselectProv.value([]);

                                var lObjetoDistrito = [];
                                var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                                multiselectDis.setDataSource(lObjetoDistrito);
                                multiselectDis.value([]);

                                lObjetoProvincia.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });

                                $.each(T_GENM_PROVINCIA, function (index, value) {
                                    var Objeto = {
                                        value: value.XPROVINCIA,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoProvincia.push(Objeto);
                                });
                                var multiselect = $("#XPROVINCIA").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoProvincia);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }
            }
        }
    });

    $("#XPROVINCIA").kendoComboBox({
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

                if ($.trim($("#XPROVINCIA").data("kendoComboBox").value()) != "" && $("#XPROVINCIA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/InspeccionListaDSA/ComboDistrito",
                        data: {
                            XPROVINCIA: $("#XPROVINCIA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var T_GENM_DISTRITO = data.T_GENM_DISTRITO;

                                var lObjetoDistrito = [];
                                var multiselectDis = $("#XDISTRITO").data("kendoComboBox");
                                multiselectDis.setDataSource(lObjetoDistrito);
                                multiselectDis.value([]);

                                lObjetoDistrito.push({
                                    value: "",
                                    text: "[SELECCIONE]"
                                });

                                $.each(T_GENM_DISTRITO, function (index, value) {
                                    var Objeto = {
                                        value: value.XDISTRITO,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoDistrito.push(Objeto);
                                });
                                var multiselect = $("#XDISTRITO").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoDistrito);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }

            }
        }
    });

    $("#XDISTRITO").kendoComboBox({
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

    $("#btnRegistrarInspeccion").click(function () {
        if (validaInspeccion()) {
            if (validaCantDisc()) {
                saveInspeccion(false);
            }
        }        
    });

    /*
    $('#FLG_SATISFACTORIA').bootstrapToggle({
        on: 'SI',
        off: 'NO'
    });*/



    $(".btncomeback").bind("click", function () {
        var urlx = '/PlanMedico/IndexMedico';

        var url = urlx;

        window.location = url;
    });

    $("#btnAddDiscrepancia").click(function () {
        //saveInspeccion(false)
        //Abrir modal de la discrepancia sin registrar la inspeccion
        if (validaInspeccion()) {
            if (saveInspeccion(true)) {

            }


        }
    });

    $("#btnModifyDiscrepancia").click(function () {
        var grid = $("#gridDiscrepancia").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

        if (selectedRows.length == 0 || selectedRows.length > 1) {
            bootbox.alert("Seleccione solo una discrepancia");
        }
        else {

            var itemDataDiscrepancia;
            $.each(checkedIds, function (index, item) {

                itemDataDiscrepancia = {
                    XID_DISCREPANCIA_MEDICO: item.XID_DISCREPANCIA_MEDICO
                }
            });

            var url = "/InspeccionMedico/Discrepancia";

            modalAjaxRequestGet2(url, "", "", 'Index=' + itemDataDiscrepancia.XID_DISCREPANCIA_MEDICO);
        }
    });

    $("#btnVerDiscrepancia").click(function () {
        var grid = $("#gridDiscrepancia").data("kendoGrid");
        var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

        if (selectedRows.length == 0 || selectedRows.length > 1) {
            bootbox.alert("Seleccione solo una discrepancia");
        }
        else {

            var itemDataDiscrepancia;
            $.each(checkedIds, function (index, item) {

                itemDataDiscrepancia = {
                    XID_DISCREPANCIA_MEDICO: item.XID_DISCREPANCIA_MEDICO
                }
            });

            var url = "/InspeccionMedico/VerDiscrepancia";

            modalAjaxRequestGet2(url, "", "", 'Index=' + itemDataDiscrepancia.XID_DISCREPANCIA_MEDICO);
        }
    });

    $("#btnGenerarOficio").click(function () {

        var url = "/OficioMedico/Index";
        var seccionModal = ".seccionModal2";
        var seccionContenedor = ".contenedor2";

        $.ajax({
            url: url + '?Index=' + $("#XID_INSPECCION_MEDICO").val(),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(seccionModal).html(data);
                $(seccionContenedor).modal('show');
            },
            error: function (xhr, ajaxOptions, thrownError) {
                console.log(xhr.status);
                console.log(xhr.responseText);
                console.log(thrownError);
            }
        });
    });


    $("#btnLevantar").bind("click", function () {
        openLevantamiento();
    });

    $("#btnExtension").bind("click", function () {
        openExtension();
    });

    $("#FLG_SATISFACTORIA").bootstrapToggle({
        on: 'INSPECCIÓN SIN DISCREPANCIA',
        off: 'INSPECCIÓN CON DISCREPANCIA'
    });

    $("#FLG_SATISFACTORIA").change(function () {
        if ($(this).prop("checked")) {
            $("#btnConDiscrepancia").hide();
        } else {
            $("#btnConDiscrepancia").show();
        }
    });

    $("#gridDiscrepancia").on("click", ".k-grid-cancel", function (e) {
        e.preventDefault();
        var grid = $("#gridDiscrepancia").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //console.log(dataItem);

        bootbox.confirm("¿Desea eliminar la discrepancia Nº " + dataItem.ORDEN + " ?", function (res) {
            if (res) {
                //console.log(dataItem.XDISCREPANCIA);

                var T_GENM_DISCREPANCIA_MEDICO = {
                    ID_USUARIO_ACT: null,
                    FEC_ACT: null,
                    XID_DISCREPANCIA_MEDICO: dataItem.XID_DISCREPANCIA_MEDICO,
                    ORDEN: dataItem.ORDEN,
                    XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val()
                }

                //console.log(T_GENM_DISCREPANCIA);

                $.ajax({
                    datatype: 'json',
                    contentType: "application/json",
                    url: '/InspeccionMedico/SaveEstadoDiscrepancia',
                    type: 'POST',
                    data: JSON.stringify({ objDiscrepancia: T_GENM_DISCREPANCIA_MEDICO }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        //console.log(data);
                        if (!data.rpta) {
                            errorAddModelo("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", data.errores);
                        } else {
                            ConsultaDiscrepancia();
                        }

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

});

function ConsultaDiscrepancia() {

    if ($("#XID_INSPECCION_MEDICO").val().trim().length > 0) {
        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/InspeccionMedico/ListarDiscrepancias',
            type: 'POST',
            data: JSON.stringify({ inspeccion: $("#XID_INSPECCION_MEDICO").val().trim() }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                console.log(data);

                gridDiscrepancias(data.l_Discrepancias);
                LimpiarChecks();
                desbloqObject();
                /*
                var grid = $("#gridDiscrepancia").data("kendoGrid");
                var dataSource = grid.dataSource;

                var total = dataSource.view().length;

                if (total == 0) {
                    $("#btnGenerarOficio").hide();
                } else {

                    var contalevant = 0;
                    var gridDiscrep = $("#gridDiscrepancia").data("kendoGrid").dataSource.data();

                    $.each(gridDiscrep, function (index, item) {
                        contalevant = contalevant + item.XVALIDA_LEVANTAMIENTO;
                    });

                    if (total == contalevant) {
                        $("#btnReiterativo").hide();
                    }
                }
                */

            }
        }).fail(function (jqxhr, textStatus, error) {
            var err = textStatus + ', ' + error;
            console.log("Request Failed: " + err);
            desbloqObject();
        });
    }
}

function gridDiscrepancias(data) {

    var grid = $("#gridDiscrepancia").kendoGrid({
        resizable: true,
        scrollable: true,
        //height: "150px",
        dataSource: {
            data: data,
            schema: {
                model: {
                    id: "XID_DISCREPANCIA_MEDICO",
                    fields: {
                        XID_DISCREPANCIA_MEDICO: { editable: false, nullable: true }
                    }
                }
            }
        },
        columns: [
            {
                title: "<input type='checkbox' class='selectAll' />",
                width: 10,
                template: "#if (XVALIDA_LEVANTAMIENTO == 0 ) {# <input type='checkbox' class='checkbox' /> #} # "
            }, {
                field: "XID_DISCREPANCIA_MEDICO",
                title: "ID_DISCREPANCIA_MEDICO",
                hidden: true
            }, {
                field: "XESTADO_DISCREPANCIA_DS",
                title: "ID_ESTADO_DISCREPANCIA_DS",
                hidden: true
            }, {
                field: "XDISCREP_CRI_COORDI_DS",
                title: "XDISCREP_CRI_COORDI_DS",
                hidden: true
            }, {
                field: "DOCUMENTO_SUSTENTO",
                title: "DOCUMENTO_SUSTENTO",
                hidden: true
            }, {
                field: "ORDEN",
                width: 20,
                title: "Nº"
            }, {
                field: "OBSERVACION_RESUMEN",
                width: 200,
                title: "DISCREPANCIA",
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "DESCRIPCION_ESTADO_DISC",
                width: 30,
                title: "ESTADO",
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "XFECHA_VENCIMIENTO",
                title: "VENCE",
                width: 30,
                attributes: {
                    style: "text-align: justify; font-size: 10px"
                }
            }, {
                field: "DESCRIPCION_CRIPTICIDAD",
                width: 40,
                title: "CRITICIDAD"
            }, {
                field: "XVALIDA_LEVANTAMIENTO",
                hidden: true
            }, {
                field: "XVALIDA_VENCIMIENTO",
                hidden: true
            }, {
                field: "XVALIDA_ESTADO",
                hidden: true
            }, {
                field: "XVALIDA_DISCREPANCIA",
                hidden: true
            }, {
                template: "#if (XVALIDA_DISCREPANCIA == 0) {# <a class='k-button k-button-icontext k-grid-cancel' ><span class='k-icon k-cancel'></span>Eliminar</a> #} # ",
                width: 50
            }
        ]

    }).data("kendoGrid");

    grid.table.on("change", ".checkbox", selectRow);

    $(".selectAll").click(function () {
        $('#gridDiscrepancia').data('kendoGrid').dataSource.read();
        $("#gridDiscrepancia").data("kendoGrid").refresh();
        var checkbox = $(this);
        checkAllCheck(checkbox);

    });

}
var checkedIds = {};

//on click of the checkbox:
function selectRow() {
    var checked = this.checked,
    row = $(this).closest("tr"),
    grid = $("#gridDiscrepancia").data("kendoGrid"),
    dataItem = grid.dataItem(row);


    if (checked) {
        //-select the row
        row.addClass("k-state-selected");
        checkedIds[dataItem.id] = {
            "XID_DISCREPANCIA_MEDICO": dataItem.XID_DISCREPANCIA_MEDICO,
            "XESTADO_DISCREPANCIA_DS": dataItem.XESTADO_DISCREPANCIA_DS,
            "XDISCREP_CRI_COORDI_DS": dataItem.XDISCREP_CRI_COORDI_DS,
            "DESCRIPCION_ESTADO_DISC": dataItem.DESCRIPCION_ESTADO_DISC,
            "ORDEN": dataItem.ORDEN,
            "XFECHA_VENCIMIENTO": dataItem.XFECHA_VENCIMIENTO,
            "DESCRIPCION_CRIPTICIDAD": dataItem.DESCRIPCION_CRIPTICIDAD,
            "DOCUMENTO_SUSTENTO": dataItem.DOCUMENTO_SUSTENTO,
            "OBSERVACION_DISC": dataItem.OBSERVACION_DISC,
            "XVALIDA_LEVANTAMIENTO": dataItem.XVALIDA_LEVANTAMIENTO,
            "XVALIDA_VENCIMIENTO": dataItem.XVALIDA_VENCIMIENTO
        };
        console.log(checkedIds);
    } else {
        //-remove selection
        delete checkedIds[dataItem.id];
        row.removeClass("k-state-selected");
        //console.log(checkedIds);
    }
}

function LimpiarChecks() {
    checkedIds = {};
    $(".k-state-selected input[type=checkbox]").each(function () {
        if (typeof this.checked != "undefined") {
            if (this.checked) {
                this.checked = false;
            }
        }
    });

    $(".k-state-selected").removeClass("k-state-selected");

}

function checkAllCheck(ele) {
    //console.log(ele);
    var grid = $('#gridDiscrepancia').data('kendoGrid');
    grid.table.find("tr")
                .find("td:first input")
                .attr("checked", ele.is(":checked"))
                .trigger("change")
    ;
}


function saveInspeccion(Flg) {

    var T_GENM_INSPECCION_MEDICO = {
        XID_INSPECCION_MEDICO: $("#XID_INSPECCION_MEDICO").val(),
        DESC_ANO: $("#DESC_ANO").val(),
        ID_MES: $("#FECHA_INSPECCION").data("kendoDatePicker").value().getMonth() + 1,
        XID_PROGRAMACION_MEDICO: $("#XID_PROGRAMACION_MEDICO").val(),
        XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value(),
        XID_GIRO: $("#XID_GIRO").data("kendoComboBox").value(),
        ID_AERODROMO: $("#ID_AERODROMO").data("kendoComboBox").value(),
        ID_TIPO_INSPECCION_MEDICO: $("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox").value(),
        ID_TIPO_LUGAR_DS: $("#ID_TIPO_LUGAR_DS").val(),
        ID_AERODROMO_INICIO: $("#ID_AERODROMO_INICIO").val(),
        XDEPARTAMENTO: $("#XDEPARTAMENTO").val(),
        XPROVINCIA: $("#XPROVINCIA").val(),
        XDISTRITO: $("#XDISTRITO").val(),
        FECHA_INSPECCION: $("#FECHA_INSPECCION").data("kendoDatePicker").value(),
        ID_PERSONA_NATURAL: $("#ID_PERSONA_NATURAL").data("kendoComboBox").value(),
        OBSERVACION: $("#OBSERVACION").val(),
        FLG_SATISFACTORIA: $('#FLG_SATISFACTORIA').is(':checked') == true ? false : true
    }
    console.log(T_GENM_INSPECCION_MEDICO);
    
    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/InspeccionMedico/SaveInspNoPrgramada',
        type: 'POST',
        data: JSON.stringify({
            o_T_GENM_INSPECCION_MEDICO: T_GENM_INSPECCION_MEDICO
        }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (data) {
            //console.log(data);

            if (!data.rpta) {
                errorAddModelo("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", data.errores);
            } else {

                $("#XID_INSPECCION_MEDICO").val(data.Id_Inspeccion);

                if (Flg) {
                    modalAjaxRequestGet2("/InspeccionMedico/Discrepancia", "", "", "");
                } else {
                    bootbox.alert({
                        message: "<b>LA INSPECCIÓN FUE REGISTRADA CON ÉXITO</b>",
                        callback: function () {
                            window.location = "/PlanMedico/IndexMedico";
                        }
                    })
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


function openLevantamiento() {

    var grid = $("#gridDiscrepancia").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

    var LEVANTADO = 1;
    var flag = 0;
    var num_dis = "";
    /*
    $.each(checkedIds, function (index, item) {

        if (LEVANTADO == item.XVALIDA_LEVANTAMIENTO) {
            flag = 1;
        }
        num_dis += item.ORDEN + "; ";
    });*/

    if (!selectedRows.length > 0) {
        bootbox.alert("Seleccione al menos una discrepancia para realizar el levantamiento");
    }
    else {


        var selectId_Discrepancia_Medico = getSelectedIdDiscrepanciaValues().join(',');
        console.log(selectId_Discrepancia_Medico);

        var o_Datos = {
            XID_DISCREPANCIA_MEDICO: selectId_Discrepancia_Medico,
            ID_TIPO_DOCU_DISCREPANCIA: 1
        }


        $.ajax({
            url: "/DocDiscrepancia/Index",
            data: o_Datos,
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {
                desbloqObject();
                $(".seccionModal2").html(data);
                $(".contenedor2").modal('show');
            }
        });

    }

}



function openExtension() {

    var grid = $("#gridDiscrepancia").data("kendoGrid");
    var selectedRows = $(".k-state-selected", "#gridDiscrepancia");

    var LEVANTADO = 1;
    var VENCIMIENTO = 1;
    var flag = 0;
    var flagFecha = 0;
    var num_dis = "";

    $.each(checkedIds, function (index, item) {

        if (VENCIMIENTO == item.XVALIDA_VENCIMIENTO) {
            flagFecha = 1;
        }
    });


    if (!selectedRows.length > 0) {
        bootbox.alert("Seleccione al menos una discrepancia para realizar la extension");
    }
    else {

        if (flagFecha == 0) {

            var selectId_Discrepancia_Medico = getSelectedIdDiscrepanciaValues().join(',');
            console.log(selectId_Discrepancia_Medico);

            var o_Datos = {
                XID_DISCREPANCIA_MEDICO: selectId_Discrepancia_Medico,
                ID_TIPO_DOCU_DISCREPANCIA: 2
            }


            $.ajax({
                url: "/DocDiscrepancia/Index",
                data: o_Datos,
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    desbloqObject();
                    $(".seccionModal2").html(data);
                    $(".contenedor2").modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione solo las discrepancias que están vencidas!!!");
        }


    }

}

function getSelectedIdDiscrepanciaValues() {
    var selectedRecords = Object.values(checkedIds);
    return selectedRecords.map(record => record.XID_DISCREPANCIA_MEDICO);
}

function validaInspeccion() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");
    var FechaInspeccion = isDate($("#FECHA_INSPECCION").val());
    var TipoLugar = $("#ID_TIPO_LUGAR_DS").val();

    if ($("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == null || $("#XID_PERSONA_JURIDICA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_PERSONA_JURIDICA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_PERSONA_JURIDICA": [{ ErrorMessage: "Debe seleccionar la empresa" }] })
    }
    if ($("#XID_GIRO").data("kendoComboBox").value() == null || $("#XID_GIRO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_GIRO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_GIRO": [{ ErrorMessage: "Debe seleccionar el giro" }] })
    }
    if (!$('#divAerodromo').is(':hidden')) {
        if ($("#ID_AERODROMO").data("kendoComboBox").value() == null || $("#ID_AERODROMO").data("kendoComboBox").value() == "") {
            flg = false;
            $('[aria-owns="ID_AERODROMO_listbox"]').parents("span").addClass("valError");
            objData.push({ "ID_AERODROMO": [{ ErrorMessage: "Debe seleccionar el aeródromo" }] })
        }
    } 
    if ($("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox").value() == null || $("#ID_TIPO_INSPECCION_MEDICO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_INSPECCION_MEDICO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_INSPECCION_MEDICO": [{ ErrorMessage: "Debe seleccionar el tipo de inspección" }] })
    }
    if ($("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == null || $("#ID_PERSONA_NATURAL").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_PERSONA_NATURAL_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_PERSONA_NATURAL": [{ ErrorMessage: "Debe seleccionar el médico" }] })
    }

    if (FechaInspeccion == false) {
        flg = false;
        $("#FECHA_INSPECCION").parents("span").addClass("valError");
        objData.push({ "FECHA_INSPECCION": [{ ErrorMessage: "Debe ingresar una fecha de inspección válida" }] })
    }
    if (TipoLugar == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_LUGAR_DS_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_TIPO_LUGAR_DS": [{ ErrorMessage: "Debe seleccionar un lugar de inspección" }] })
    } else {

        if (TipoLugar == 883) {
            if ($("#ID_AERODROMO_INICIO").val().trim() == "") {
                flg = false;
                $('[aria-owns="ID_AERODROMO_INICIO_listbox"]').parents("span").addClass("valError");
                objData.push({ "ID_AERODROMO_INICIO": [{ ErrorMessage: "Debe seleccionar un aeródromo" }] })
            }
        }

        if (TipoLugar == 902) {
            if ($("#XDEPARTAMENTO").val().trim() == "") {
                flg = false;
                $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe seleccionar un departamento" }] })
            }

            if ($("#XPROVINCIA").val().trim() == "") {
                flg = false;
                $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPROVINCIA": [{ ErrorMessage: "Debe seleccionar una provincia" }] })
            }

            if ($("#XDISTRITO").val().trim() == "") {
                flg = false;
                $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe seleccionar un distrito" }] })
            }
        }
    }

    if ($("#OBSERVACION").val() == "") {
        flg = false;
        $("#OBSERVACION").parents("span").addClass("valError");
        objData.push({ "OBSERVACION": [{ ErrorMessage: "Debe ingresar una observación" }] })
    }


    if (flg) {
        $("#divErrorDatosInspeccion").hide();
    }
    else {
        $("#divErrorDatosInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosInspeccion"></ul>');
        errorAddJS("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", objData)
    }

    return flg;
}


function validaCantDisc() {
    var objData = [];
    var flg = true;
    $(".valError").removeClass("valError");

    var flg_discrepancia = !$('#FLG_SATISFACTORIA').is(':checked');
    var counta = $("#gridDiscrepancia").data("kendoGrid").dataSource.view().length;
    console.log(flg_discrepancia);
    console.log(counta);

    if (flg_discrepancia) {
        if (counta == 0) {
            flg = false;
            objData.push({ "btnAddDiscrepancia": [{ ErrorMessage: "Debe registrar al menos una discrepancia" }] })
        }
    }

    if (flg) {
        $("#divErrorDatosInspeccion").hide();
    }
    else {
        $("#divErrorDatosInspeccion").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosInspeccion"></ul>');
        errorAddJS("divErrorDatosInspeccion", "ulListaErrorDatosInspeccion", objData)
    }

    return flg;
}