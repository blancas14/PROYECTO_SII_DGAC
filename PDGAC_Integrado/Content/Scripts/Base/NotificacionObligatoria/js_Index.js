$(document).ready(function () {

    $("#FECHA_SUCESO").css("width", "100%").kendoDatePicker();
    $('#datetimepickerHoraRegistro').clockpicker();
    /*
    $("#XID_PERSONA_JURIDICA").kendoComboBox({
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
    */

    $("#XID_GIRO").kendoComboBox({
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

                if ($.trim($("#XID_GIRO").data("kendoComboBox").value()) != "" && $("#XID_GIRO").data("kendoComboBox").value() != null) {
                    $.ajax({
                        type: "POST",
                        dataType: "json",
                        url: "/NotificacionObligatoria/ListaHabilitacion",
                        data: {
                            Id_PJ: $("#XID_PERSONA_JURIDICA").val(),
                            Id_Giro: $("#XID_GIRO").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorLista", "ulListaError", data.errores);
                            } else {
                                var l_Habilitacion = data.l_Habilitacion;

                                var lObjetoHabilitacion = [];
                                var multiselectHab = $("#XID_HABILITACION").data("kendoComboBox");
                                multiselectHab.setDataSource(lObjetoHabilitacion);
                                multiselectHab.value([]);

                                lObjetoHabilitacion.push({
                                    value: "",
                                    text: ""
                                });

                                $.each(l_Habilitacion, function (index, value) {
                                    var Objeto = {
                                        value: value.XHABILITACION,
                                        text: value.DESCRIPCION
                                    }
                                    lObjetoHabilitacion.push(Objeto);
                                });
                                var multiselect = $("#XID_HABILITACION").data("kendoComboBox");
                                multiselect.setDataSource(lObjetoHabilitacion);
                                multiselect.value([]);
                            }

                            desbloqObject();
                        }
                    });
                }

            }
        }
    });

    $("#XID_HABILITACION").kendoComboBox({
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

    $("#XID_LUGAR").kendoComboBox({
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

    //Datos del Notificador
    $("#FECHA_NOTIFICA").css("width", "100%").kendoDatePicker();

    $("#XTIPO_DOCU_NOTIFICADOR_NO").kendoComboBox({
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

            LimpiarRepresentante();
            $("#NUMERO_DNI_NOTIFICADOR_NO").val('');
            $("#btnAddRepresentante").toggleDisable();
        }
    });

    //buscar Notificador
    $("#btnSearchRepresentante").click(function () {
        _GetInfoRepresentante();
    });

    $('#NUMERO_DNI_NOTIFICADOR_NO').keypress(function (e) {
        if (e.keyCode == 13) {
            _GetInfoRepresentante();
        }
    });

    //Datos Aeronave
    loadDatosBasico();

    $("#gridDatosBasico").on("click", ".k-grid-EliminarMatricula", function (e) {
        e.preventDefault();
        var grid = $("#gridDatosBasico").data("kendoGrid");
        var dataItem = grid.dataItem($(this).closest("tr"));
        //var itemData = grid.dataItem(grid.select());

        bootbox.confirm("¿Está seguro de eliminar la matricula " + dataItem.MATRICULA + " ?", function (res) {
            if (res) {
                grid.dataSource.remove(dataItem);

            }
        });

    });

    $("#XID_AERONAVE_PA").kendoComboBox({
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
                LimpiarMatricula();
                if ($.trim($("#XID_AERONAVE_PA").data("kendoComboBox").value()) != "" && $("#XID_AERONAVE_PA").data("kendoComboBox").value() != null) {
                    $.ajax({
                        dataType: "json",
                        url: "/NotificacionObligatoria/ListarMatricula",
                        data: {
                            Index: $("#XID_AERONAVE_PA").data("kendoComboBox").value()
                        },
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.valid) {
                                                                
                                errorAddMessage("divErrorDatosBasico", "ulListaErrorDatosBasico", data.dato.MESSAGE);
                                $("#btnAddMatricula").toggleDisable();
                            }
                            else {                                
                                $('#ID_AERONAVE_PA').val(data.dato.ID_AERONAVE_PA);
                                $('#MATRICULA').val(data.dato.MATRICULA);
                                $('#XID_MODELO_PA').val(data.dato.XMODELO_PA);
                                $('#DESC_MODELO').val(data.dato.XDESMODELO);
                                $('#NRO_SERIE').val(data.dato.NUMERO_SERIE);
                                $("#btnAddMatricula").toggleEnable();
                            }

                            desbloqObject();

                        }
                    });
                }
            }
        }
    });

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

    $("#ID_AERODROMO_DESTINO").kendoComboBox({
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

    $("#btnAddMatricula").toggleDisable();

    $("#btnAddMatricula").click(function () {
        AddMatricula();
    });

    //DATOS FASE Y NATURALEZA DE VUELO
    $("#XID_NATURALEZA_VUELO").kendoComboBox({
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

    $("#XID_FASE_VUELO").kendoComboBox({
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

    //DATOS AMBIENTALES
    $("#XID_TIPO_PRECIPITACION").kendoComboBox({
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

    $("#XID_TIPO_INTENSIDAD").kendoComboBox({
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

    $("#XID_TIPO_HELADA").kendoComboBox({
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

    $("#XID_ESTADO_PISTA").kendoComboBox({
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

    $("#XID_TIPO_CATEGORIA").kendoComboBox({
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

    $("#XID_TIPO_VISIBILIDAD").kendoComboBox({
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

    $("#XID_TIPO_NIEBLA").kendoComboBox({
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

    $("#XID_TIPO_TURBULENCIA").kendoComboBox({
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

});

function LimpiarRepresentante() {

    $("#NOMBRE_NOTIFICADOR_NO").val('');
    $("#APELLIDO_PATERNO_NOTIFICADOR_NO").val('');
    $("#APELLIDO_MATERNO_NOTIFICADOR_NO").val('');
    $("#DIRECCION_NOTIFICADOR_NO").val('');
    $("#CORREO_NOTIFICADOR_NO").val('');
    $("#TELEFONO_NOTIFICADOR_NO").val('');
    $("#DESC_CARGO_NOTIFICADOR_NO").val('');
}

function _GetInfoRepresentante() {
    if (ValidaInfoRepresentante()) {
        LimpiarRepresentante();
        $.ajax({
            dataType: "json",
            url: "/NotificacionObligatoria/GetDatosNotificador",
            data: {
                XID_TIPO_DOCUMENTO: $("#XTIPO_DOCU_NOTIFICADOR_NO").val(),
                NUMERO_DOCUMENTO: $("#NUMERO_DNI_NOTIFICADOR_NO").val()
            },
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                if (!data.rpta) {
                    errorAddMessage("divErrorDatosNotificador", "ulListaErrorDatosNotificador", data.errores);
                    if (data.flg_conexion) {
                        //$("#btnAddRepresentante").toggleDisable();
                    } else {
                        $("#NOMBRE_NOTIFICADOR_NO").val('');
                        $("#APELLIDO_PATERNO_NOTIFICADOR_NO").val('');
                        $("#APELLIDO_MATERNO_NOTIFICADOR_NO").val('');
                        $("#NOMBRE_NOTIFICADOR_NO").toggleEnable();
                        $("#APELLIDO_PATERNO_NOTIFICADOR_NO").toggleEnable();
                        $("#APELLIDO_MATERNO_NOTIFICADOR_NO").toggleEnable();
                        //$("#btnAddRepresentante").toggleEnable();
                    }

                }
                else {
                    $('#NOMBRE_NOTIFICADOR_NO').val(data.dato.NOMBRE);
                    $('#APELLIDO_PATERNO_NOTIFICADOR_NO').val(data.dato.APELLIDO_PATERNO);
                    $('#APELLIDO_MATERNO_NOTIFICADOR_NO').val(data.dato.APELLIDO_MATERNO);
                    //$("#btnAddRepresentante").toggleEnable();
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

function ValidaInfoRepresentante() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XTIPO_DOCU_NOTIFICADOR_NO").data("kendoComboBox").value() == null || $("#XTIPO_DOCU_NOTIFICADOR_NO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XTIPO_DOCU_NOTIFICADOR_NO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XTIPO_DOCU_NOTIFICADOR_NO": [{ ErrorMessage: "Debe seleccionar un tipo de documento" }] })
    }
    if ($("#NUMERO_DNI_NOTIFICADOR_NO").val().trim() == "") {
        flg = false;
        objData.push({ "NUMERO_DNI_NOTIFICADOR_NO": [{ ErrorMessage: "Debe ingresar el número de documento" }] })
    }

    if (flg) {
        $("#divErrorDatosNotificador").hide();
    }
    else {
        $("#divErrorDatosNotificador").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosNotificador"></ul>');
        errorAddJS("divErrorDatosNotificador", "ulListaErrorDatosNotificador", objData)
    }

    return flg;
}

function loadDatosBasico() {

    $("#gridDatosBasico").html('');

    var dataSource = new kendo.data.DataSource({
        transport: {
            read: {
                type: "POST",
                url: "/NotificacionObligatoria/ListarDatosBasico",
                contentType: "application/json",
                dataType: 'json'
            },
            parameterMap: function (options, operation) {
                return JSON.stringify({ Index: $('#XID_SUCESO_NO').val() });
            }
        },
        schema: {
            data: "l_DATOS_BASICO",
            total: "pageSize",
            type: 'json',
            model: {
                fields: {
                    XID_DATOS_BASICO_NO: { type: "string" },
                    ID_AERONAVE_PA: { type: "string" },
                    MATRICULA: { type: "string" },
                    NRO_SERIE: { type: "string" },
                    XID_MODELO_PA: { type: "string" },
                    DESC_MODELO: { type: "string" },                    
                    ID_AERODROMO_ORIGEN: { type: "string" },
                    ID_AERODROMO_DESTINO: { type: "string" },
                    DESC_AERODROMO_ORIGEN: { type: "string" },
                    DESC_AERODROMO_DESTINO: { type: "string" },
                    RUMBO: { type: "string" },
                    VELOCIDAD: { type: "string" },
                    NIVEL_VUELO_ALTITUD: { type: "string" },
                    IAS: { type: "string" },
                    FLG_EDTOPS: { type: "boolean" },
                    FIR: { type: "string" },
                    ID_FASE_VUELO: { type: "string" },
                    DESC_FASE_VUELO: { type: "string" }
                }
            }
        }

    });

    var grid = $("#gridDatosBasico").kendoGrid({

        dataSource: dataSource,
        selectable: true,
        columns: [
            {
                field: "XID_DATOS_BASICO_NO",
                title: "XID_DATOS_BASICO_NO",
                hidden: true
            }, {
                field: "ID_AERONAVE_PA",
                title: "ID_AERONAVE_PA",
                hidden: true
            }, {
                field: "MATRICULA",
                title: "MATRICULA",
                flex: 1
            }, {
                field: "NRO_SERIE",
                title: "NRO_SERIE",
                flex: 1
            }, {
                field: "XID_MODELO_PA",
                title: "XID_MODELO_PA",
                hidden: true
            }, {
                field: "DESC_MODELO",
                title: "MODELO",
                flex: 1
            }, {
                field: "ID_AERODROMO_ORIGEN",
                title: "ID_AERODROMO_ORIGEN",
                hidden: true
            }, {
                field: "ID_AERODROMO_DESTINO",
                title: "ID_AERODROMO_DESTINO",
                hidden: true
            }, {
                field: "DESC_AERODROMO_ORIGEN",
                title: "ORIGEN",
                flex: 1
            }, {
                field: "DESC_AERODROMO_DESTINO",
                title: "DESTINO",
                flex: 1
            }, {
                field: "ID_FASE_VUELO",
                title: "ID_FASE_VUELO",
                hidden: true
            }, {
                field: "DESC_FASE_VUELO",
                title: "FASE VUELO",
                flex: 1
            }, {
                field: "RUMBO",
                title: "RUMBO",
                flex: 1
            }, {
                field: "VELOCIDAD",
                title: "VELOCIDAD",
                flex: 1
            }, {
                field: "NIVEL_VUELO_ALTITUD",
                title: "NIVEL VUELO/ALTITUD",
                flex: 1
            }, {
                field: "IAS",
                title: "IAS",
                flex: 1
            }, {
                field: "FLG_EDTOPS",
                title: "EDTOPS",
                template: "# if (FLG_EDTOPS == true) {# <input type='checkbox' checked='checked' disabled='disabled'/> # } else {# <input type='checkbox' disabled='disabled'/> #} #",
                width: 150
            }, {
                field: "FIR",
                title: "FIR",
                flex: 1
            }, {
                title: "<div align=center>ACCIONES</div>",
                template: " <div align=center> " +
                            "<a class='btn btn-primary btn-xs k-grid-EliminarMatricula' data-toggle='tooltip' data-placement='bottom' title='Eliminar Matricula'><span class='glyphicon glyphicon-trash'></span></a> " +
                            "</div>",
                width: 100
            }
        ]
    }).data("kendoGrid");

}

function AddMatricula() {
    if (ValidaMatricula()) {

        var gridDatosBasico = $("#gridDatosBasico").data("kendoGrid").dataSource.data();
        var flg = true;


        $.each(gridDatosBasico, function (index, item) {
            if ($.trim(item.MATRICULA) == $.trim($("#MATRICULA").val())) {
                bootbox.alert("La matricula ya esta agregada");
                flg = false;
                return false;
            }
        })


        if (flg) {
            $("#gridDatosBasico")
                        .data("kendoGrid")
                        .dataSource
                        .insert({
                            XID_DATOS_BASICO_NO: "",
                            ID_AERONAVE_PA: $("#ID_AERONAVE_PA").val(),
                            MATRICULA: $("#MATRICULA").val(),
                            XID_MODELO_PA: $("#XID_MODELO_PA").val(),
                            DESC_MODELO: $("#DESC_MODELO").val(),
                            NRO_SERIE: $("#NRO_SERIE").val(),
                            ID_AERODROMO_ORIGEN: $("#ID_AERODROMO_ORIGEN").val(),
                            ID_AERODROMO_DESTINO: $("#ID_AERODROMO_DESTINO").val(),
                            DESC_AERODROMO_ORIGEN: $("#DESC_AERODROMO_ORIGEN").val(),
                            DESC_AERODROMO_DESTINO: $("#DESC_AERODROMO_DESTINO").val(),
                            RUMBO: $("#RUMBO").val(),
                            VELOCIDAD: $("#VELOCIDAD").val(),
                            NIVEL_VUELO_ALTITUD: $("#NIVEL_VUELO_ALTITUD").val(),
                            IAS: $("#IAS").val(),
                            FLG_EDTOPS: $("#FLG_EDTOPS").val(),
                            FIR: $("#FIR").val(),
                            ID_FASE_VUELO: $("#ID_FASE_VUELO").val()
                        });
            LimpiarMatricula();
            $("#XID_AERONAVE_PA").data("kendoComboBox").value('');
        }
    }
}

function ValidaMatricula() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_AERONAVE_PA").data("kendoComboBox").value() == null || $("#XID_AERONAVE_PA").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_AERONAVE_PA_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_AERONAVE_PA": [{ ErrorMessage: "Debe seleccionar una matricula" }] })
    }

    if ($("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == null || $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_ORIGEN": [{ ErrorMessage: "Debe seleccionar un origen" }] })
    }

    if ($("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == null || $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="ID_AERODROMO_DESTINO_listbox"]').parents("span").addClass("valError");
        objData.push({ "ID_AERODROMO_DESTINO": [{ ErrorMessage: "Debe seleccionar un destino" }] })
    }

    if (flg) {
        $("#divErrorDatosBasico").hide();
    }
    else {
        $("#divErrorDatosBasico").html('<strong>No se puede grabar</strong><ul id="ulListaErrorDatosBasico"></ul>');
        errorAddJS("divErrorDatosBasico", "ulListaErrorDatosBasico", objData)
    }

    return flg;

}

function LimpiarMatricula() {

    $("#XID_DATOS_BASICO_NO").val('');    
    $("#ID_AERONAVE_PA").val('');
    $("#MATRICULA").val('');
    $("#DESC_MODELO").val('');
    $("#NRO_SERIE").val('');
    $("#ID_AERODROMO_ORIGEN").data("kendoComboBox").value('');
    $("#ID_AERODROMO_DESTINO").data("kendoComboBox").value('');
    $("#DESC_AERODROMO_ORIGEN").val('');
    $("#DESC_AERODROMO_DESTINO").val('');
    $("#RUMBO").val('');
    $("#VELOCIDAD").val('');
    $("#NIVEL_VUELO_ALTITUD").val('');
    $("#IAS").val('');
    $("#FIR").val('');

}

function KeepAlive() {
    http_request = new XMLHttpRequest();
    http_request.open('GET', keepAliveUrl);
    http_request.send(null);
    //console.log(keepAliveUrl);
    //console.log(':)');
};
setInterval(KeepAlive, 200000);