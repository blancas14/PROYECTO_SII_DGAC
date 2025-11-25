$(document).ready(function () {

    $(".kComboBox").css("width", "100%").kendoComboBox();

    $("#FEC_HECHO").css("width", "100%").kendoDatePicker();
    $("#FEC_HECHO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#FEC_SOMETIMIENTO").css("width", "100%").kendoDatePicker();
    $("#FEC_SOMETIMIENTO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    var xinfractor = $("#ID_TIPO_INFRACTOR").val();
    var xsolicitante = $("#ID_SOLICITANTE").val();

    $("#CBX_INFRACTOR").hide();
    $("#div_representante").hide();

    if (xsolicitante == '1') {
        $("#div_docsolicitante").hide();
    }



    $("#addSearchSolicitante").click(function () {


        var dato_solicitante = $("#XID_TIPO_SOLICITANTE").val();

        if (dato_solicitante.length > 0) {

            var url = $(this).attr('data-url') + '?solicitante=' + dato_solicitante;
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
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione un Tipo de Solicitante");
        }


    });



    $('#CBX_INFRACTOR').click(function () {

        if ($('#CBX_INFRACTOR').is(':checked')) {
            EvaluaRegistroManualInfractor(true);
            LimpiarCamposInfractor();
        }
        else {
            EvaluaRegistroManualInfractor(false);
            LimpiarCamposInfractor();
        }

    });

    $('#CBX_SOLICITANTE').click(function () {

        if ($('#CBX_SOLICITANTE').is(':checked')) {

            LimpiarCamposSolicitante();
        }
        else {

            LimpiarCamposSolicitante();
        }

    });

    //BUSTAMOS DATOS DEL INFRACTOR
    $("#addSearchInfractor").click(function () {

        $(".valError").removeClass("valError");

        $("#divErrorInfraccion2").hide();

        var dato_infractor = $("#XID_TIPO_INFRACTOR").val();

        var cbx_infractor = $('#CBX_INFRACTOR').is(':checked');

        console.log(dato_infractor);

        if (dato_infractor.length > 0) {

            var url = $(this).attr('data-url') + '?infractor=' + dato_infractor + '&cbx_infractor=' + cbx_infractor;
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
                },
                success: function (data) {
                    desbloqObject();
                    $(seccionModal).html(data);
                    $(seccionContenedor).modal('show');
                }
            });

        }
        else {
            bootbox.alert("Seleccione un Tipo de Infractor");
        }


    });


    $("#XID_TIPO_INFRACTOR").change(function () {
        LimpiarCamposInfractor();
        $("#TXT_REPRESENTANTE_INFRACTOR").val('');
        EvaluaRegistroManualInfractor($('#CBX_INFRACTOR').is(':checked'));
        $(".valError").removeClass("valError");
        $("#divErrorInfraccion2").hide();
        _RefreshCategoria();
    });


    $("#XID_TIPO_SOLICITANTE").change(function () {
        LimpiarCamposSolicitante();
        EvaluaRegistroSolicitante();
        $("#TXT_REPRESENTANTE_INFRACTOR").val('');
        $(".valError").removeClass("valError");
        $("#divErrorInfraccion2").hide();
    });


    $("#XID_DOC_ORIGEN").change(function () {
        
        if (GetFlgTipoDoc($(this).val())) {
                    $(".carac_tramite").hide();
                    $("#str_doc_sometimiento").show();
                    $("#str_doc_sometimiento").focus();
                }
        else {
                    $("#str_doc_sometimiento").hide();
                    $(".carac_tramite").show();
                    $("#NUM_DOC_ORIGEN_SOME").focus();
        }

    });


    $("#XID_TIPO_INFRACCION").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        change: function (e) {

            if ($("#XID_TIPO_INFRACCION").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
            }
        }
    });

    $("#XAERODROMO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XAERODROMO",
        placeholder:"AERODROMO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XANO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XANO",
        placeholder: "AÑO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_DOC_ORIGEN").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_DOC_TRAMITE",
        placeholder: "DOCUMENTO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_TIPO_SOLICITANTE").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XID_TIPO_SOLICITANTE",
        placeholder: "SOLICITANTE",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });

    $("#XID_ANO_ORIGEN").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XANO",
        placeholder: "AÑO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        },
    });



    $("#XDEPARTAMENTO").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XDEPARTAMENTO",
        placeholder: "DEPARTAMENTO",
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
            //LISTAMOS LOS AERODROMOS
            $.ajax({
                dataType: "json",
                url: "/InfraccionAereo/ListarAerodromo",
                data: {
                    XDEPARTAMENTO: dataItem.XDEPARTAMENTO
                },
                success: function (data) {

                    var options = [{
                        XAERODROMO: "",
                        DESCRIPCION: ""
                    }];
                    $.each(data, function (i, item) {
                        var option = {
                            XAERODROMO: item.XAERODROMO,
                            DESCRIPCION: item.DESCRIPCION
                        }
                        options.push(option)
                    });

                    var select = $("#XAERODROMO").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
            });
        }
    });


    $("#XPROVINCIA").css("width", "100%").kendoComboBox({
        dataTextField: "DESCRIPCION",
        dataValueField: "XPROVINCIA",
        placeholder: "PROVINCIA",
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
        placeholder: "DISTRITO",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });

    $("#XID_CATEGORIA_INFRACTOR").css("width", "100%").kendoComboBox({
        dataTextField: "label",
        dataValueField: "value",
        placeholder: "SELECCIONE CATEGORÍA",
        filter: "contains",
        change: function () {
            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }
        }
    });


    cargarGridInfractores();


    $("#btnAddInfractor").click(function () {

        if(ValidaDatosInfrcator() )
        {
            if (EvaluaConincidencias()) {
                $("#gridInfractores")
                                       .data("kendoGrid")
                                       .dataSource
                                       .insert({
                                           XID_INFRACTOR_JIAC: 0,
                                           XID_TIPO_INFRACTOR: $("#XID_TIPO_INFRACTOR").data("kendoComboBox").value(),
                                           XID_INFRACTOR: $("#XID_PERSONA_JURIDICA").val().trim() + $("#XID_PERSONAL_AERONAUTICO").val().trim(),
                                           TIPO: $('#XID_TIPO_INFRACTOR').find('option:selected').text(),
                                           DOCUMENTO: $("#TXT_DOCUMENTO_INFRACTOR").val(),
                                           INFRACTOR: $("#TXT_NOMBRE_INFRACTOR").val(),
                                           XID_CATEGORIA_INFRACTOR: $("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox").value(),
                                           CATEGORIA: $("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox").text()
                                       });

                LimpiarCamposInfractor();
                $("#TXT_REPRESENTANTE_INFRACTOR").val('');

                var Count_Row = $("#gridInfractores").data("kendoGrid").dataSource.data().length
                var msms = Count_Row + ' Infractores';

                $("#lblCantInfractores").html(msms);
            }

        }

    });

    $("#btnRemoveInfractor").click(function () {

        var dataDetalleInfractor = $("#gridInfractores").data("kendoGrid");
        var itemDataInfractor = dataDetalleInfractor.dataItem(dataDetalleInfractor.select());
        if (itemDataInfractor != undefined) {
            $("#gridInfractores")
                        .data("kendoGrid")
                        .dataSource
                        .remove(itemDataInfractor);

            var Count_Row = $("#gridInfractores").data("kendoGrid").dataSource.data().length
            var msms = Count_Row + ' Infractores';

            $("#lblCantInfractores").html(msms);

        }
        else {
            bootbox.alert("Debe Seleccionar un Infractor");
        }


    });

    $('[data-toggle="tooltip"]').tooltip();

    $("#gridInfractores").on("click", ".k-grid-RptViewDetaill", function (e) {
        e.preventDefault();
        var grid = $("#gridInfractores").data("kendoGrid");
        var dataItem = grid.dataItem($(e.currentTarget).closest("tr"));
        console.log(dataItem.XID_TIPO_INFRACTOR + '||' + dataItem.XID_INFRACTOR);
        /*
        $(this).data("url", "/CargaReportesRai/VerReporteRai?Index=" + dataItem.XID_REPORTE_RAI);
        $(location).attr("href", $(this).data('url'));
        */
    });


    var maxLength = 300;

    $('#txa_descInfracccion').keyup(function () {
        var length = $(this).val().length;
        var length = maxLength - length;
        $('#lblDescInfraccion').text(length + ' caracteres restantes');
    });


    $("#btnRegistrarInfraccion").click(function () {


        if (validaSaveInfractor()) {

            var T_GENM_INFRACCION = {
                ID_INFRACCION: 0,
                XID_TIPO_INFRACCION: $("#XID_TIPO_INFRACCION").data("kendoMultiSelect").value().join(),
                XID_INFRACCION: $("#XID_INFRACCION").val().trim(),
                XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").val().trim(),
                NUM_DOC_TRAMITE: $("#NUMERO_DOCUMENTO").val(),
                XANO: $("#XANO").val(),
                STR_DOCUMENTO_SOMETIMIENTO: $("#STR_DOCUMENTO_SOMETIMIENTO").val(),
                XID_TIPO_INFRACTOR: $("#XID_TIPO_INFRACTOR").val(),
                FLG_INFRACTOR: $('#CBX_INFRACTOR').is(':checked') == true ? true : false,
                DOC_INFRACTOR: $("#TXT_DOCUMENTO_INFRACTOR").val(),
                XID_PERSONA_JURIDICA: $("#XID_PERSONA_JURIDICA").val(),
                XID_PERSONAL_AERONAUTICO: $("#XID_PERSONAL_AERONAUTICO").val(),
                XID_PERSONA_NATURAL: $("#XID_PERSONA_NATURAL").val(),
                DESC_INFRACCION: $("#txa_descInfracccion").val(),
                UBIGEO: $("#XDISTRITO").val(),
                XAERODROMO: $("#XAERODROMO").val(),
                FEC_HECHO: $("#FEC_HECHO").val(),

                XID_TIPO_SOLICITANTE: $("#XID_TIPO_SOLICITANTE").val(),

                XID_PERSONAL_JURIDICA_SOL: $("#XID_PERSONAL_JURIDICA_SOL").val(),
                XID_PERSONAL_NATURAL_SOL: $("#XID_PERSONAL_NATURAL_SOL").val(),
                XID_UNIDAD_ORGANICA: $("#XID_UNIDAD_ORGANICA").val(),

                NOMBRE_SOLICITANTE: $("#TXT_NOMBRE_SOLICITANTE").val(),
                XID_TIPO_DOC_ORIGEN_SOME: $("#XID_DOC_ORIGEN").val(),
                NUM_DOC_ORIGEN_SOME: $("#TXT_NRO_DOC_SOMETIMIENTO").val(),
                XID_ANO_ORIGEN_SOM: $("#XID_ANO_ORIGEN").val(),
                SEGMENT_DOC_OIGEN_SOME: $("#TXT_SEGMENT_DOCUMENTO").val(),
                FEC_ORIGEN_SOM: $("#FEC_SOMETIMIENTO").val(),
                FLG_ESTADO: true,
                ID_USUARIO_REG: null,
                FEC_REG: null,
                ID_USUARIO_ACT: null,
                FEC_ACT: null
            }

            var l_Infractores = [];
            var gridInfractores = $("#gridInfractores").data("kendoGrid").dataSource.data();


            $.each(gridInfractores, function (index, item) {
                var objInfractores = {
                    ID_INFRACTOR_JIAC: 0,
                    XID_TIPO_INFRACTOR: item.XID_TIPO_INFRACTOR,
                    XID_INFRACTOR: item.XID_INFRACTOR,
                    XID_CATEGORIA_INFRACTOR : item.XID_CATEGORIA_INFRACTOR
                }

                l_Infractores.push(objInfractores);
            })


            console.log(T_GENM_INFRACCION);
            console.log(l_Infractores);

            
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/InfraccionAereo/SaveInfraccionMuliple',
                type: 'POST',
                data: JSON.stringify({
                    objinfraccion: T_GENM_INFRACCION,
                    l_Infractores: l_Infractores
                }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {
                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorInfraccion2", "ulListaErrorInfraccion2", data.errores);
                    } else {

                        $(location).attr("href", "Index");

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

function _SelectCategoria(value) {
    if (value != null) {
        if ($.trim(value).length > 0) {
            $.ajax({
                dataType: "json",
                url: "/InfraccionAereo/ListarCategoria",
                data: {
                    value: value,
                    XID_TIPO_INFRACTOR: $("#XID_TIPO_INFRACTOR").data("kendoComboBox").value()
                },
                success: function (data) {
                    console.log(data);
                    var options = [{
                        value: "",
                        label: ""
                    }];
                    $.each(data, function (i, item) {
                        console.log(item);
                        var option = {
                            value: item.value,
                            label: item.label
                        }
                        options.push(option)
                    });

                    console.log(options);

                    var select = $("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox");
                    select.setDataSource(options);
                    select.value([]);
                }
            });
        }
        else {
            var options = [{
                value: "",
                label: ""
            }];
            var select = $("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox");
            select.setDataSource(options);
            select.value([]);
        }
    }
}
    
function _RefreshCategoria() {
    var options = [];
    var select = $("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox");
    select.setDataSource(options);
    select.value([]);
}


function validaSaveInfractor() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    var Count_Row = $("#gridInfractores").data("kendoGrid").dataSource.data().length;

    if ($("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_TRAMITE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_TRAMITE": [{ ErrorMessage: "Debe seleccionar un tipo de trámite" }] })
    }

    if ($("#NUMERO_DOCUMENTO").val() == null || $("#NUMERO_DOCUMENTO").val().trim() == "") {
        flg = false;
        $('#NUMERO_DOCUMENTO').parents("span").addClass("valError");
        objData.push({ "NUMERO_DOCUMENTO": [{ ErrorMessage: "Debe ingresar un numero de trámite" }] })
    }

    if ($("#XANO").data("kendoComboBox").value() == null || $("#XANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XANO": [{ ErrorMessage: "Debe seleccionar el año del trámite" }] })
    }

    if (Count_Row == 0)
    {
        flg = false;
        $('#gridInfractores').parents("span").addClass("valError");
        objData.push({ "gridInfractores": [{ ErrorMessage: "Debe seleccionar almenos un infractor" }] })
    }

    if ($("#XID_TIPO_INFRACCION").data("kendoMultiSelect").value() == null || $("#XID_TIPO_INFRACCION").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_INFRACCION_taglist XID_TIPO_INFRACCION_listbox"]').parent("div").addClass("valError");
        objData.push({ "XID_TIPO_INFRACCION": [{ ErrorMessage: "Debe seleccionar un tipo de infracción" }] })
    }

    if ($("#txa_descInfracccion").val() == null || $("#txa_descInfracccion").val().trim() == "") {
        flg = false;
        $('#txa_descInfracccion').parents("span").addClass("valError");
        objData.push({ "txa_descInfracccion": [{ ErrorMessage: "Debe ingresar una descripción para la infracción" }] })
    }

    if ($("#XDISTRITO").data("kendoComboBox").value() == null || $("#XDISTRITO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XDISTRITO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XDISTRITO": [{ ErrorMessage: "Debe seleccionar el lugar del hecho" }] })
    }

    if ($("#FEC_HECHO").val().trim() == "" || $("#FEC_HECHO").data("kendoDatePicker").value() == null || $("#FEC_HECHO").val() == '01/01/1900') {
        flg = false;
        $("#FEC_HECHO").parents("span").addClass("valError");
        objData.push({ "FEC_HECHO": [{ ErrorMessage: "Debe seleccionar la fecha del hecho" }] })
    }

    if ($("#XID_TIPO_SOLICITANTE").data("kendoComboBox").value() == null || $("#XID_TIPO_SOLICITANTE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_SOLICITANTE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_SOLICITANTE": [{ ErrorMessage: "Debe seleccionar el tipo de solicitante" }] })
    }

    if ($("#TXT_NOMBRE_SOLICITANTE").val() == null || $("#TXT_NOMBRE_SOLICITANTE").val().trim() == "") {
        flg = false;
        $('#TXT_NOMBRE_SOLICITANTE').parents("span").addClass("valError");
        objData.push({ "TXT_NOMBRE_SOLICITANTE": [{ ErrorMessage: "Debe ingresar un solicitante" }] })
    }

    if ($("#XID_DOC_ORIGEN").data("kendoComboBox").value() == null || $("#XID_DOC_ORIGEN").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_DOC_ORIGEN_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_DOC_ORIGEN": [{ ErrorMessage: "Debe seleccionar el tipo de documento para el sometimiento" }] })
    }
    else {
        if (GetFlgTipoDoc($("#XID_DOC_ORIGEN").val())) {
            
            if ($("#STR_DOCUMENTO_SOMETIMIENTO").val() == null || $("#STR_DOCUMENTO_SOMETIMIENTO").val().trim() == "") {
                flg = false;
                $('#STR_DOCUMENTO_SOMETIMIENTO').parents("span").addClass("valError");
                objData.push({ "STR_DOCUMENTO_SOMETIMIENTO": [{ ErrorMessage: "Debe Ingresar la descripción de la Carta" }] })
            }
        }
        else {

            if ($("#TXT_NRO_DOC_SOMETIMIENTO").val() == null || $("#TXT_NRO_DOC_SOMETIMIENTO").val().trim() == "") {
                flg = false;
                $('#TXT_NRO_DOC_SOMETIMIENTO').parents("span").addClass("valError");
                objData.push({ "TXT_NRO_DOC_SOMETIMIENTO": [{ ErrorMessage: "Debe ingresar el numero de documento para el sometimiento" }] })
            }
            if ($("#XID_ANO_ORIGEN").data("kendoComboBox").value() == null || $("#XID_ANO_ORIGEN").data("kendoComboBox").value() == "") {
                flg = false;
                $('[aria-owns="XID_ANO_ORIGEN_listbox"]').parents("span").addClass("valError");
                objData.push({ "XID_ANO_ORIGEN": [{ ErrorMessage: "Debe seleccionar el año de la documentación del sometimiento" }] })
            }
            if ($("#TXT_SEGMENT_DOCUMENTO").val() == null || $("#TXT_SEGMENT_DOCUMENTO").val().trim() == "") {
                flg = false;
                $('#TXT_SEGMENT_DOCUMENTO').parents("span").addClass("valError");
                objData.push({ "TXT_SEGMENT_DOCUMENTO": [{ ErrorMessage: "Debe ingresar la referencia de la documentación" }] })
            }
        }
    }

    if ($("#FEC_SOMETIMIENTO").val().trim() == "" || $("#FEC_SOMETIMIENTO").data("kendoDatePicker").value() == null || $("#FEC_SOMETIMIENTO").val() == '01/01/1900') {
        flg = false;
        $("#FEC_SOMETIMIENTO").parents("span").addClass("valError");
        objData.push({ "FEC_SOMETIMIENTO": [{ ErrorMessage: "Debe ingresar la fecha del origen de sometimiento" }] })
    }

    


    if (flg) {
        $("#divErrorInfraccion2").hide();
    }
    else {
        $("#divErrorInfraccion2").html('<strong>No se puede grabar</strong><ul id="divErrorInfraccion2"></ul>');
        errorAddJS("divErrorInfraccion2", "divErrorInfraccion2", objData)
    }

    return flg;

}

function GetFlgTipoDoc(_docSometimiento) {
    var result = false;
    $.ajax({
        dataType: "json",
        async:false,
        url: "/InfraccionAereo/EvaluaDocSometimiento",
        data: {
            XID_DOC_ORIGEN: _docSometimiento
        },
        success: function (data) {
            result = data;
        }
    });

    console.log(result);

    return result;
}

function EvaluaConincidencias() {

    var objData = [];
    var flg = true;

    var _registro = $("#XID_TIPO_INFRACTOR").data("kendoComboBox").value() + '||' + $("#XID_PERSONA_JURIDICA").val().trim() + $("#XID_PERSONAL_AERONAUTICO").val().trim() + '||' + $("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox").value();
    var gridInfractores = $("#gridInfractores").data("kendoGrid").dataSource.data();
    var dato = '';
    var cont = 0;
    $.each(gridInfractores, function (index, item) {
        dato = item.XID_TIPO_INFRACTOR +'||'+ item.XID_INFRACTOR+'||'+item.XID_CATEGORIA_INFRACTOR;
        if (_registro == dato) cont++;
    });

    if (cont > 0) {
        flg = false
        $('[aria-owns="TXT_NOMBRE_INFRACTOR"]').parents("span").addClass("valError");
        objData.push({ "TXT_NOMBRE_INFRACTOR": [{ ErrorMessage: "Ya esta registrado el Infractor" }] })
    };

    if (flg) {
        $("#divErrorInfraccion2").hide();
    }
    else {
        $("#divErrorInfraccion2").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInfraccion2"></ul>');
        errorAddJS("divErrorInfraccion2", "ulListaErrorInfraccion2", objData)
    }

    return flg;
}


function ValidaDatosInfrcator() {

    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#XID_TIPO_INFRACTOR").data("kendoComboBox").value() == null || $("#XID_TIPO_INFRACTOR").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_INFRACTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_INFRACTOR": [{ ErrorMessage: "Debe Seleccionar el tipo de Infractor" }] })
    }

    if ($("#TXT_DOCUMENTO_INFRACTOR").val() == null || $("#TXT_DOCUMENTO_INFRACTOR").val().trim() == "") {
        flg = false;
        $('[aria-owns="TXT_DOCUMENTO_INFRACTOR"]').parents("span").addClass("valError");
        objData.push({ "TXT_DOCUMENTO_INFRACTOR": [{ ErrorMessage: "Debe Seleccionar un Infractor" }] })
    }

    if ($("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox").value() == null || $("#XID_CATEGORIA_INFRACTOR").data("kendoComboBox").text() == "") {
        flg = false;
        $('[aria-owns="XID_CATEGORIA_INFRACTOR_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_CATEGORIA_INFRACTOR": [{ ErrorMessage: "Debe Seleccionar el tipo de Categoría" }] })
    }

    if (flg) {
        $("#divErrorInfraccion2").hide();
    }
    else {
        $("#divErrorInfraccion2").html('<strong>No se puede grabar</strong><ul id="ulListaErrorInfraccion2"></ul>');
        errorAddJS("divErrorInfraccion2", "ulListaErrorInfraccion2", objData)
    }

    return flg;

}


function cargarGridInfractores() {

    $("#gridInfractores").html('');

    var dataSource = null;

    $("#gridInfractores").kendoGrid({

        dataSource: dataSource,
        scrollable: true,
        pageable: false,
        selectable: "simple",
        //height: 400,
        columns: [
            {
                field: "XID_INFRACTOR_JIAC",
                title: "ID_INFRACTOR_JIAC",
                hidden: true
            }, {
                field: "XID_TIPO_INFRACTOR",
                title: "XID_TIPO_INFRACTOR",
                hidden: true
            },{
                field: "XID_INFRACTOR",
                title: "XID_INFRACTOR",
                hidden: true
            }, {
                field: "TIPO",
                title: "<div style='text-align:center;'><strong>TIPO</strong></div>",
                width: 200
            }, {
                field: "DOCUMENTO",
                title: "<div style='text-align:center;'><strong>DOCUMENTO</strong></div>",
                width:150
            },{
                field: "INFRACTOR",
                title: "<div style='text-align:center;'><strong>INFRACTOR</strong></div>",
                width: 350
            }, {
                field: "XID_CATEGORIA_INFRACTOR",
                title: "XID_CATEGORIA_INFRACTOR",
                hidden: true
            }, {
                field: "CATEGORIA",
                title: "<div style='text-align:center;'><strong>CATEGORÍA</strong></div>",
                width: 300
            }/*, {
                title: "<div align=center><strong>ACCIONES</strong></div>",
                template: "<div align=center> " +
                          "<a class='btn btn-primary btn-xs k-grid-RptViewDetaill' data-toggle='tooltip' data-placement='bottom' title='Ver Informacion del Infractor'><span class='glyphicon glyphicon-zoom-in'></span></a> " +
                          "</div>",
                width: 75
            }*/
        ]
    }).data("kendoGrid");

}


function LimpiarCamposInfractor() {
    $("#TXT_DOCUMENTO_INFRACTOR").val('');
    $("#XID_PERSONA_JURIDICA").val('');
    $("#XID_PERSONAL_AERONAUTICO").val('');
    $("#TXT_NOMBRE_INFRACTOR").val('');
    $("#TXT_CONDICION_INFRACTOR").val('');

    _RefreshCategoria();
}

function LimpiarCamposSolicitante() {

    $("#TXT_DOC_SOLICITANTE").val('');
    $("#XID_UNIDAD_ORGANICA").val('');
    $("#XID_PERSONAL_JURIDICA_SOL").val('');
    $("#XID_PERSONAL_NATURAL_SOL").val('');
    $("#TXT_NOMBRE_SOLICITANTE").val('');
}






function EvaluaRegistroManualInfractor(parametro) {

    var tipo_infractor = $("#XID_TIPO_INFRACTOR").val();

    $.ajax({
        dataType: "json",
        url: "/InfraccionAereo/EvaluaInfractor",
        data: {
            XID_TIPO_INFRACTOR: tipo_infractor
        },
        success: function (data) {
            var infractor = data;
            LimpiarCamposInfractor();

            if (infractor == '1') {
                $("#CBX_INFRACTOR").attr('checked', false);
                $("#CBX_INFRACTOR").hide();
                $("#div_representante").show();
            }
            else if (infractor == '2') {
                //$("#CBX_INFRACTOR").show();
                $("#div_representante").hide();
            }

        }
    });
}

function EvaluaRegistroSolicitante() {
    var tipo_solicitante = $("#XID_TIPO_SOLICITANTE").val();

    $.ajax({
        dataType: "json",
        url: "/InfraccionAereo/EvaluaSolicitante",
        data: {
            XID_TIPO_SOLICITANTE: tipo_solicitante
        },
        success: function (data) {
            var solicitante = data;


            if (solicitante == '1') {
                $("#div_docsolicitante").hide();
            }
            else {
                $("#div_docsolicitante").show();
            }

        }
    });
}
