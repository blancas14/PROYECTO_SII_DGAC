var contigencia = false;
$(document).ready(function () {
    $(window).load(function () {
        $('[data-toggle="tooltip"]').tooltip();
        $(".KendoCombo").css("width", "100%").kendoComboBox({});
        $("#origen").hide();
        $("#div_dependencia").hide();

        $("#XFLG_NACIONALIDAD").change(function () {

            if ($("#XFLG_NACIONALIDAD").val() == '1') {
                $("#origen").hide();
            }
            else {
                $("#origen").show();
            }
        });

        $("#RAZON_SOCIAL_DEPEN").keyup(function () {
            $('#LBLRUC').html('');
            $("#XPERSONAJURIDICA_DEPEN").val('');
        });

        //EVENTO KEYPRESSED PARA LA BUSQUEDA DE PERSONAS JURIDICAS
        $('#RAZON_SOCIAL_DEPEN').typeahead({
            source: function (query, process) {
                $('#LBLRUC').html('');
                $("#XPERSONAJURIDICA_DEPEN").val('');
                return $.getJSON(
                    '/PersonaJuridicaCert/ListaPersonaJuridica',
                    { filtro: query },
                    function (data) {
                        //console.log(data);
                        var dato = [];
                        $.each(data.l_Autocomplete, function (index, item) {
                            dato.push({
                                label: item.label,
                                value: item.value
                            });
                        });
                        return process(dato);
                    });
            },
            displayText: function (item) { return item.label; },
            afterSelect: function (item) {
                //console.log(item.value);
                $("#XPERSONAJURIDICA_DEPEN").val(item.value);
                $.ajax({
                    dataType: "json",
                    url: "/PersonaJuridicaCert/GetRUC",
                    data: {
                        XPERSONAJURIDICA: item.value
                    },
                    success: function (data) {
                        console.log(data);
                        $("#LBLRUC").html(data.dato);
                    }
                });
            }
        });

        $('#RUC').keypress(function (e) {
            var len_ruc = $.trim($('#RUC').val().length);

            if (e.keyCode == 13 && len_ruc == 11) {
                BuscarPorRUC();
            }
        });

        $("#btnCancelarPorRuc").click(function (e) {
            var persona = $("#XPERSONAJURIDICA").val().trim();
            if (persona == "") {
                $("#RUC").removeAttr("readonly");
                $("#RAZON_SOCIAL").val('');
                $("#NOMBRE_COMERCIAL").val('');
                $("#DIRECCIONPJ").val('');
                $("#RUC").val('');
                $("#XDEPARTAMENTO").val('');
                $("#XPROVINCIA").val('');
                $("#XDISTRITO").val('');
                $("#DESC_DEPARTAMENTO").val('');
                $("#DESC_PROVINCIA").val('');
                $("#DESC_DISTRITO").val('');
                $("#DESC_CONDICION").val('');
                $("#XPAIS").val('');
                $("#XPAIS_ORIGEN").val('');
                $("#TIPO_CONTRIBUYENTE").val('');
                $("#ACTIVIDAD_ECONIMICA").val('');
                $("#TELEFONO1").val('');
                $("#TELEFONO2").val('');
                $("#EMAIL").val('');
                $("#DESC_ESTADO").val('');
                $("#divError").hide();
                $("#RUC").focus();
            } else {
            }
        });

        $('#FLG_RUC').click(function () {
            if ($('#FLG_RUC').is(':checked')) {
                //console.log('enabled');
                Limpiar_Campos();
                Enabled_Ruc();
            }
            else {
                //console.log('disabled');
                Limpiar_Campos();
                Disabled_Ruc();
            }
        });

        $("#XDEPARTAMENTO").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XDEPARTAMENTO",
            filter: "contains",
            change: function () {

                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
                var options = [{
                    XDISTRITO: "",
                    DESCRIPCION: ""
                }];
                var select = $("#XDISTRITO").data("kendoComboBox");
                select.setDataSource(options);
                select.value([]);
            },
            select: function (e) {
                var dataItem = this.dataItem(e.item.index());
                //LISTAMOS LAS PROVINCIAS
                $.ajax({
                    dataType: "json",
                    url: "/InfraccionAereo/ListarProvincia",
                    data: {
                        XDEPARTAMENTO: dataItem.XDEPARTAMENTO
                    },
                    success: function (data) {
                        var options = [{
                            XPROVINCIA: "",
                            DESCRIPCION: ""
                        }];
                        $.each(data, function (i, item) {
                            var option = {
                                XPROVINCIA: item.XPROVINCIA,
                                DESCRIPCION: item.DESCRIPCION
                            }
                            options.push(option)
                        });

                        var select = $("#XPROVINCIA").data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);
                    }
                });
            }
        });

        $("#XPROVINCIA").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XPROVINCIA",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            },
            select: function (e) {
                var dataItem = this.dataItem(e.item.index());
                $.ajax({
                    dataType: "json",
                    url: "/InfraccionAereo/ListarDistrito",
                    data: {
                        XPROVINCIA: dataItem.XPROVINCIA
                    },
                    success: function (data) {
                        var options = [{
                            XDISTRITO: "",
                            DESCRIPCION: ""
                        }];
                        $.each(data, function (i, item) {
                            var option = {
                                XDISTRITO: item.XDISTRITO,
                                DESCRIPCION: item.DESCRIPCION
                            }
                            options.push(option)
                        });

                        var select = $("#XDISTRITO").data("kendoComboBox");
                        select.setDataSource(options);
                        select.value([]);
                    }
                });
            }
        });

        $("#XDISTRITO").css("width", "100%").kendoComboBox({
            dataTextField: "DESCRIPCION",
            dataValueField: "XDISTRITO",
            filter: "contains",
            change: function () {
                var cmb = this;
                if (cmb.selectedIndex < 0) {
                    cmb.value('');
                }
            }
        });

        if ($.trim($("#XPERSONAJURIDICA").val()) == '') {
            $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("hide");
            $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("hide");
            $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("hide");
            $("#RAZON_SOCIAL_DEPEN").attr('readonly', 'readonly');
        }

        $('#FLG_DEPENDENCIA').click(function () {
            if (!$('#FLG_DEPENDENCIA').is(':checked')) {
                $("#XPERSONAJURIDICA_DEPEN").val('');
                $("#LBLRUC").html('');
                $("#RAZON_SOCIAL_DEPEN").attr('readonly', 'readonly');
                $("#RAZON_SOCIAL_DEPEN").val('');
            }
            else {
                $("#XPERSONAJURIDICA_DEPEN").val('');
                $("#LBLRUC").html('');
                $("#RAZON_SOCIAL_DEPEN").removeAttr('readonly');
                $("#RAZON_SOCIAL_DEPEN").focus();
                $("#RAZON_SOCIAL_DEPEN").val('');
            }
        });

        $("#btnGrabarPersonaJuridica").click(function (e) {
            bootbox.confirm("¿Desea grabar a la nueva persona juridica?", function (res) {
                if (res) {
                    if (ValidaSavePersonaJuridica()) {
                        var oPERSONAJURIDICA = {
                            ID_PERSONA_JURIDICA: $("#ID_PERSONA_JURIDICA").val(),
                            XPERSONAJURIDICA: $("#XPERSONAJURIDICA").val(),
                            FLG_RUC: $('#FLG_RUC').is(':checked') == true ? true : false, //
                            RUC: $("#RUC").val(),
                            RAZON_SOCIAL: $("#RAZON_SOCIAL").val(),
                            NOMBRE_COMERCIAL: $("#NOMBRE_COMERCIAL").val(),
                            TIPO_CONTRIBUYENTE: $("#TIPO_CONTRIBUYENTE").val(), //
                            ACTIVIDAD_ECONIMICA: $("#ACTIVIDAD_ECONIMICA").val(), //
                            DESC_ESTADO: $("#DESC_ESTADO").val(),   //
                            DESC_CONDICION: $("#DESC_CONDICION").val(),
                            FLG_NACIONALIDAD: $('#XFLG_NACIONALIDAD').val() == "1" ? true : false,
                            XPAIS_ORIGEN: $('#XFLG_NACIONALIDAD').val() == "0" ? $("#XPAIS_ORIGEN").val() : null,
                            XDEPARTAMENTO: $('#FLG_RUC').is(':checked') == true ? (contigencia == false ? null : $("#XDEPARTAMENTO").val()) : $("#XDEPARTAMENTO").val(),
                            XPROVINCIA: $('#FLG_RUC').is(':checked') == true ? (contigencia == false ? null : $("#XPROVINCIA").val()) : $("#XPROVINCIA").val(),
                            XDISTRITO: $('#FLG_RUC').is(':checked') == true ? (contigencia == false ? null : $("#XDISTRITO").val()) : $("#XDISTRITO").val(),
                            DESC_DEPARTAMENTO: $("#DESC_DEPARTAMENTO").val(),
                            DESC_PROVINCIA: $("#DESC_PROVINCIA").val(),
                            DESC_DISTRITO: $("#DESC_DISTRITO").val(),
                            DIRECCION: $("#DIRECCIONPJ").val(),
                            DIRECCION_ALTERNATIVA: $("#DIRECCION_ALTERNATIVA").val(),
                            //XPAIS: $("#XPAIS").val(),
                            TELEFONO1: $("#TELEFONO1").val(),
                            TELEFONO2: $("#TELEFONO2").val(),
                            EMAIL: $("#EMAIL").val(),
                            PAGINA_WEB: $("#PAGINA_WEB").val(),
                            CODIGO_OACI: $("#CODIGO_OACI").val(),
                            FLG_DEPENDENCIA: $('#FLG_DEPENDENCIA').is(':checked') == true ? true : false, //
                            XPERSONAJURIDICA_DEPEN: $("#XPERSONAJURIDICA_DEPEN").val(),  //
                            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
                            ID_USUARIO_REG: $("#ID_USUARIO_REG").val(),
                            FEC_REG: $("#FEC_REG").val(),
                            ID_USUARIO_ACT: $("#ID_USUARIO_ACT").val(),
                            FEC_ACT: $("#FEC_ACT").val()
                        };
                        console.log(oPERSONAJURIDICA);
                        $.ajax({
                            datatype: 'json',
                            contentType: "application/json",
                            url: '/PersonaJuridicaCert/SavePersonaJuridica',
                            type: 'POST',
                            data: JSON.stringify({ oPERSONAJURIDICA: oPERSONAJURIDICA }),
                            beforeSend: function () {
                            },
                            success: function (data) {
                                console.log(data);
                                if (!data.rpta) {
                                    errorAddModelo("divErrorPersonaJuridica", "ulListaErrorPersonaJuridica", data.errores);
                                } else {
                                    if ($("#XTIPO_USUARIO").val() == "DGAC") {
                                        window.location = data.url;
                                    } else {
                                        bootbox.alert("El registro de la Empresa esta completo!");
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
            });
        });
    });
});

function ValidaSavePersonaJuridica() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($('#FLG_RUC').is(':checked')) {
        if ($("#RUC").val().trim() == "") {
            flg = false;
            objData.push({ "RUC": [{ ErrorMessage: "Debe ingresar el RUC" }] })
        }
        if ($("#RUC").val().trim().length != 11) {
            flg = false;
            objData.push({ "RUC": [{ ErrorMessage: "El RUC debe contener 11 digitos" }] })
        }
        if ($("#RAZON_SOCIAL").val().trim() == "") {
            flg = false;
            objData.push({ "RAZON_SOCIAL": [{ ErrorMessage: "La empresa Debe Contar con una Razon Social" }] })
        }
        if ($("#XFLG_NACIONALIDAD").data("kendoComboBox").value() == "0") {
            if ($("#XPAIS_ORIGEN").data("kendoComboBox").value() == null || $("#XPAIS_ORIGEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XPAIS_ORIGEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPAIS_ORIGEN": [{ ErrorMessage: "Debe Seleccionar el Pais de Origen" }] })
            }
        }
        if ($("#TELEFONO1").val().trim() == "" && $("#TELEFONO2").val().trim() == "") {
            flg = false;
            objData.push({ "TELEFONO1": [{ ErrorMessage: "Debe Ingresar almenos un teléfono" }] })
        }
    }
    else {
        if ($("#RAZON_SOCIAL").val().trim() == "") {
            flg = false;
            objData.push({ "RAZON_SOCIAL": [{ ErrorMessage: "La empresa Debe Contar con una Razon Social" }] })
        }
        if ($("#XFLG_NACIONALIDAD").data("kendoComboBox").value() == "0") {
            if ($("#XPAIS_ORIGEN").data("kendoComboBox").value() == null || $("#XPAIS_ORIGEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XPAIS_ORIGEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPAIS_ORIGEN": [{ ErrorMessage: "Debe Seleccionar el Pais de Origen" }] })
            }
        }
        if ($("#XFLG_NACIONALIDAD").data("kendoComboBox").value() == "1") {
            if ($("#XDEPARTAMENTO").data("kendoComboBox").value() == null || $("#XDEPARTAMENTO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDEPARTAMENTO": [{ ErrorMessage: "Debe Seleccionar un Departamento" }] })
            }
            if ($("#XPROVINCIA").data("kendoComboBox").value() == null || $("#XPROVINCIA").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("valError");
                objData.push({ "XPROVINCIA": [{ ErrorMessage: "Debe Seleccionar una Provincia" }] })
            }
            if ($("#XDISTRITO").data("kendoComboBox").value() == null || $("#XDISTRITO").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
                objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe Seleccionar un Distrito" }] })
            }
        }
        if ($("#TELEFONO1").val().trim() == "" && $("#TELEFONO2").val().trim() == "") {
            flg = false;
            objData.push({ "TELEFONO1": [{ ErrorMessage: "Debe Ingresar almenos un teléfono" }] })
        }
        if ($('#FLG_DEPENDENCIA').is(':checked')) {
            if ($("#XPERSONAJURIDICA_DEPEN").val().trim() == "") {
                flg = false;
                objData.push({ "RAZON_SOCIAL_DEPEN": [{ ErrorMessage: "Debe Asignar una Empresa" }] })
            }
        }
    }
    if (flg) {
        $("#divErrorPersonaJuridica").hide();
    }
    else {
        $("#divErrorPersonaJuridica").html('<strong>No se puede grabar</strong><ul id="ulListaErrorPersonaJuridica"></ul>');
        errorAddJS("divErrorPersonaJuridica", "ulListaErrorPersonaJuridica", objData)
    }
    return flg;
}

function Enabled_Ruc() {
    //Limpiar_Campos();
    $("#RAZON_SOCIAL").attr('readonly', 'readonly');
    $("#TIPO_CONTRIBUYENTE").attr('readonly', 'readonly');
    $("#ACTIVIDAD_ECONIMICA").attr('readonly', 'readonly');
    $("#DESC_ESTADO").attr('readonly', 'readonly');
    $("#DESC_CONDICION").attr('readonly', 'readonly');
    $("#DESC_DEPARTAMENTO").attr('readonly', 'readonly');
    $("#DESC_PROVINCIA").attr('readonly', 'readonly');
    $("#DESC_DISTRITO").attr('readonly', 'readonly');
    $("#DIRECCIONPJ").attr('readonly', 'readonly');

    $("#RUC").show();
    $("#btnCancelarPorRuc").show();
    $("#RUC").focus();

    $("#DESC_DEPARTAMENTO").show();
    $("#DESC_PROVINCIA").show();
    $("#DESC_DISTRITO").show();

    //$("#XDEPARTAMENTO").show();
    //$("#XPROVINCIA").show();
    //$("#XDISTRITO").show();

    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").addClass("hide");
    $('[aria-owns="XPROVINCIA_listbox"]').parents("span").addClass("hide");
    $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("hide");

    $("#div_dependencia").hide();

    $(".valError").removeClass("valError");
    $("#divErrorPersonaJuridica").hide();
}

function Disabled_Ruc() {
    //Limpiar_Campos();
    $("#RAZON_SOCIAL").removeAttr('readonly');
    $("#TIPO_CONTRIBUYENTE").removeAttr('readonly');
    $("#ACTIVIDAD_ECONIMICA").removeAttr('readonly');
    $("#DESC_ESTADO").removeAttr('readonly');
    $("#DESC_CONDICION").removeAttr('readonly');
    $("#DESC_DEPARTAMENTO").removeAttr('readonly');
    $("#DESC_PROVINCIA").removeAttr('readonly');
    $("#DESC_DISTRITO").removeAttr('readonly');
    $("#DIRECCIONPJ").removeAttr('readonly');
    $("#RUC").hide();
    $("#btnCancelarPorRuc").hide();
    $("#RAZON_SOCIAL").focus();

    $("#DESC_DEPARTAMENTO").hide();
    $("#DESC_PROVINCIA").hide();
    $("#DESC_DISTRITO").hide();

    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").removeClass("hide");
    $('[aria-owns="XPROVINCIA_listbox"]').parents("span").removeClass("hide");
    $('[aria-owns="XDISTRITO_listbox"]').parents("span").removeClass("hide");
    $("#div_dependencia").show();

    $(".valError").removeClass("valError");
    $("#divErrorPersonaJuridica").hide();
}

function Activar_Contingencia() {
    //Habilitamos los campos
    $("#RAZON_SOCIAL").removeAttr('readonly');
    $("#TIPO_CONTRIBUYENTE").removeAttr('readonly');
    $("#ACTIVIDAD_ECONIMICA").removeAttr('readonly');
    $("#DESC_ESTADO").removeAttr('readonly');
    $("#DESC_CONDICION").removeAttr('readonly')
    $("#DESC_DEPARTAMENTO").removeAttr('readonly');
    $("#DESC_PROVINCIA").removeAttr('readonly');
    $("#DESC_DISTRITO").removeAttr('readonly');
    $("#DIRECCIONPJ").removeAttr('readonly');

    $("#RUC").focus();

    $("#DESC_DEPARTAMENTO").hide();
    $("#DESC_PROVINCIA").hide();
    $("#DESC_DISTRITO").hide();
    $('[aria-owns="XDEPARTAMENTO_listbox"]').parents("span").removeClass("hide");
    $('[aria-owns="XPROVINCIA_listbox"]').parents("span").removeClass("hide");
    $('[aria-owns="XDISTRITO_listbox"]').parents("span").removeClass("hide");

    $(".valError").removeClass("valError");
    $("#divErrorPersonaJuridica").hide();
}

function Limpiar_Campos() {
    $("#RUC").removeAttr("readonly");
    $("#RUC").val('');

    $("#RAZON_SOCIAL").val('');
    $("#NOMBRE_COMERCIAL").val('');
    $("#TIPO_CONTRIBUYENTE").val('');
    $("#ACTIVIDAD_ECONIMICA").val('');
    $("#DESC_ESTADO").val('');
    $("#DESC_CONDICION").val('');

    $("#DESC_DEPARTAMENTO").val('');
    $("#DESC_PROVINCIA").val('');
    $("#DESC_DISTRITO").val('');
    $("#XDEPARTAMENTO").val('');
    $("#XPROVINCIA").val('');
    $("#XDISTRITO").val('');
    $("#DIRECCIONPJ").val('');
    $("#DIRECCION_ALTERNATIVA").val();

    $("#TELEFONO1").val('');
    $("#TELEFONO2").val('');
    $("#EMAIL").val('');
    $("#PAGINA_WEB").val('');
    $("#CODIGO_OACI").val('');

    $("#FLG_DEPENDENCIA").attr("checked") ? 1 : 0;
    $("#RAZON_SOCIAL_DEPEN").val('');

    $("#LBLRUC").html('');
}

function BuscarPorRUC() {
    $("#divErrorPersonaJuridica").hide();
    $("divErrorSunat").hide();
    $(".valError").removeClass("valError");
    var Ruc = $("#RUC").val();

    $.ajax({
        datatype: 'json',
        contentType: "application/json",
        url: '/PersonaJuridicaCert/BuscarPersonaJuridica',
        type: 'POST',
        data: JSON.stringify({ Ruc: Ruc }),
        beforeSend: function () {
            bloquoteObject();
        },
        success: function (JsonResponse) {
            console.log(JsonResponse);
            if (!JsonResponse.rpta) {
                errorAddModelo("divErrorSunat", "ulListaErrorSunat", JsonResponse.lista);
                const listaValues = Object.values(JsonResponse.lista);
                if (listaValues.some(item => item === "El servicio con SUNAT no está operativo en estos momentos. Vuelva a intentarlo más tarde o ingrese los datos manualmente bajo su propia responsabilidad.")) {
                    contigencia = true;
                    Activar_Contingencia();
                }
            } else {
                var data = JsonResponse.l_Persona_Juridica;
                //console.log(data);
                $("#RAZON_SOCIAL").val(data[0].RAZON_SOCIAL);
                $("#NOMBRE_COMERCIAL").val(data[0].NOMBRE_COMERCIAL);
                $("#DIRECCIONPJ").val(data[0].DIRECCION);
                $("#RUC").removeAttr("readonly").attr("readonly", "readonly");
                $("#XDEPARTAMENTO").val(data[0].XDEPARTAMENTO);
                $("#XPROVINCIA").val(data[0].XPROVINCIA);
                $("#XDISTRITO").val(data[0].XDISTRITO);
                $("#DESC_DEPARTAMENTO").val(data[0].DESC_DEPARTAMENTO);
                $("#DESC_PROVINCIA").val(data[0].DESC_PROVINCIA);
                $("#DESC_DISTRITO").val(data[0].DESC_DISTRITO);
                $("#DESC_CONDICION").val(data[0].DESC_CONDICION);
                $("#DESC_ESTADO").val(data[0].DESC_ESTADO);
                //SeleccionarPeru();
                $("#XDEPARTAMENTO").removeAttr("disabled").attr("disabled", "disabled");
                $("#XPROVINCIA").removeAttr("disabled").attr("disabled", "disabled");
                $("#TIPO_CONTRIBUYENTE").val(data[0].TIPO_CONTRIBUYENTE);
                $("#ACTIVIDAD_ECONIMICA").val(data[0].ACTIVIDAD_ECONIMICA);
                $("#TELEFONO1").val(data[0].TELEFONO1);
                $("#TELEFONO2").val(data[0].TELEFONO2);
                $("#EMAIL").val(data[0].EMAIL);
            }
            desbloqObject();
        }
    }).fail(function (jqxhr, textStatus, error) {
        var err = textStatus + ', ' + error;
        console.log("Request Failed: " + err);
        desbloqObject();
    });
}