$(document).ready(function () {
    $(window).load(function () {

    });

    var fecIngreso = $("#fecIngreso").html();

    $("#FEC_OFICIO").kendoDatePicker({
        min: kendo.parseDate(fecIngreso, "dd-MM-yyyy HH:mm"),
        max: new Date()
    });

    $("#FEC_OFICIO").kendoMaskedTextBox({
        mask: "00/00/0000"
    });

    $("#XID_TIPO_DOC_TRAMITE").css("width", "130px").kendoComboBox({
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
        },
    });

    $("#XID_ESTADO_RESPUESTA_REUNION").css("width", "100%").kendoComboBox({
        placeholder: "[SELECCIONE]",
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            var cmb = this;
            if (cmb.selectedIndex < 0) {
                cmb.value('');
            }

        }
    });

    $("#XID_ANO").css("width", "100px").kendoComboBox({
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
        },
    });

    $("#btnRegistraratencion").click(function () {

        if (ValidaDatosAtencion()) {

            var T_GENM_RESPUESTA_REUNION = {
                XID_DESIGNACION_REUNION: $("#XID_DESIGNACION_REUNION").val(),
                XID_TIPO_DOC_TRAMITE: $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value(),
                NUM_DOC_TRAMITE: $("#NUM_DOC_TRAMITE").val(),
                XID_ANO: $("#XID_ANO").data("kendoComboBox").value(),
                FEC_OFICIO: $("#FEC_OFICIO").val(),
                RESUMEN_RESPUESTA: $("#RESUMEN_RESPUESTA").val(),
                XID_ESTADO_RESPUESTA_REUNION :$("#XID_ESTADO_RESPUESTA_REUNION").data("kendoComboBox").value(),
                XID_RESPUESTA_REUNION:$("#XID_RESPUESTA_REUNION").val()
            }

            console.log(T_GENM_RESPUESTA_REUNION);

            
            $.ajax({
                datatype: 'json',
                contentType: "application/json",
                url: '/BandeActividades/SaveAtencion',
                type: 'POST',
                data: JSON.stringify({ objRespuesta: T_GENM_RESPUESTA_REUNION }),
                beforeSend: function () {
                    bloquoteObject();
                },
                success: function (data) {

                    console.log(data);
                    if (!data.rpta) {
                        errorAddModelo("divErrorAtenderActividad", "ulListaErrorAtenderActividad", data.errores);
                    } else {

                        $("#contenedor").modal('hide');
                        cargarGridActividades();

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


    $("#btnAdjuntar").click(function () {

        var url = $(this).attr('data-url') + '?xid_respuesta_reunion=' + $("#XID_RESPUESTA_REUNION").val() + '&xid_orden=' + $("#XID_ORDEN").val();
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
    });

    $("#btn_ResuelveItems").click(function () {
        var dataDetalleActividad = $("#gridBandejaInicio").data("kendoGrid");
        var itemDataActividad = dataDetalleActividad.dataItem(dataDetalleActividad.select());
        var url = $(this).attr('data-ruta') + '?xid_designacion_reunion=' + itemDataActividad.XID_DESIGNACION_REUNION + '&xid_proceso_certificacion=' + itemDataActividad.XID_PROCESO_CERTIFICACION + '&xid_certif_reunines=' + itemDataActividad.XID_CERTIF_REUNINES;
        $(location).attr("href", url);
    });


});

function ValidaDatosAtencion() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;

    if ($("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == null || $("#XID_TIPO_DOC_TRAMITE").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_TIPO_DOC_TRAMITE_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_TIPO_DOC_TRAMITE": [{ ErrorMessage: "Debe seleccionar un tipo de tramite" }] })
    }

    if ($("#NUM_DOC_TRAMITE").val().trim() == "") {
        flg = false;
        objData.push({ "NUM_DOC_TRAMITE": [{ ErrorMessage: "Debe ingresar el numero del Oficio" }] })
    }

    if ($("#XID_ANO").data("kendoComboBox").value() == null || $("#XID_ANO").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ANO_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ANO": [{ ErrorMessage: "Debe seleccionar un año" }] })
    }

    if ($("#FEC_OFICIO").val().trim() != "" && ($("#FEC_OFICIO").data("kendoDatePicker").value() == null || $("#FEC_OFICIO").val() == '01/01/1900')) {
        flg = false;
        $("#FEC_OFICIO").parents("span").addClass("valError");
        objData.push({ "FEC_OFICIO": [{ ErrorMessage: "Debe ingresar una fecha valida para el oficio" }] })
    }

    if ($("#XID_ESTADO_RESPUESTA_REUNION").data("kendoComboBox").value() == null || $("#XID_ESTADO_RESPUESTA_REUNION").data("kendoComboBox").value() == "") {
        flg = false;
        $('[aria-owns="XID_ESTADO_RESPUESTA_REUNION_listbox"]').parents("span").addClass("valError");
        objData.push({ "XID_ESTADO_RESPUESTA_REUNION": [{ ErrorMessage: "Debe seleccionar el estado de la atención" }] })
    }

    if (flg) {
        $("#divErrorAtenderActividad").hide();
    }
    else {
        $("#divErrorAtenderActividad").html('<strong>No se puede grabar</strong><ul id="ulListaErrorAtenderActividad"></ul>');
        errorAddJS("divErrorAtenderActividad", "ulListaErrorAtenderActividad", objData)
    }

    return flg;

}
