$(document).ready(function () {
    
    $("#FECHA_REVISION").css("width", "100%").kendoDatePicker();
    $("#REVISION").autoNumeric('init', { vMin: 0, vMax: 9999999999999999999999999, aSep: '' });

    $("#ID_GIROS").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function () {

            if ($("#ID_GIROS").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);

            }

            if ($.trim($("#ID_GIROS").data("kendoMultiSelect").value()) != "" && $("#ID_GIROS").data("kendoMultiSelect").value() != null) {

                $.ajax({
                    datatype: 'json',
                    url: '/ListaPruebaSeguridad/GetListaFiltros',
                    type: 'POST',
                    contentType: "application/json",
                    data: JSON.stringify({                        
                        Id_Giro: $.trim($("#ID_GIROS").data("kendoMultiSelect").value().join())
                    }),
                    beforeSend: function () {
                        bloquoteObject();
                    },
                    success: function (data) {

                        if (!data.rpta) {
                            errorAddModelo("divError", "ulListaError", data.errores);
                        } else {

                            var T_GENM_HABILITACION = data.o_Lista.l_T_GENM_HABILITACION;
                            var T_MAE_TIPO_PRUEBA_SEGURIDAD = data.o_Lista.l_T_MAE_TIPO_PRUEBA_SEGURIDAD;

                            var lObjetoHab = [];
                            var multiselectHab = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoHab);
                            multiselectHab.value([]);

                            var lObjetoPrueba = [];
                            var multiselectHab = $("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect");
                            multiselectHab.setDataSource(lObjetoPrueba);
                            multiselectHab.value([]);


                            lObjetoHab.push({
                                value: 0,
                                text: "SIN HABILITACION"
                            });

                            $.each(T_GENM_HABILITACION, function (index, value) {
                                var Objeto = {
                                    value: value.ID_HABILITACION,
                                    text: value.DESCRIPCION
                                }
                                lObjetoHab.push(Objeto);
                            });
                            var multiselect = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoHab);
                            multiselect.value([]);


                            

                            $.each(T_MAE_TIPO_PRUEBA_SEGURIDAD, function (index, value) {
                                var Objeto = {
                                    value: value.ID_TIPO_PRUEBA_SEGURIDAD,
                                    text: value.DESCRIPCION
                                }
                                lObjetoPrueba.push(Objeto);
                            });
                            var multiselect = $("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect");
                            multiselect.setDataSource(lObjetoPrueba);
                            multiselect.value([]);


                        }
                        desbloqObject();
                    }
                }).fail(function (jqxhr, textStatus, error) {
                    var err = textStatus + ', ' + error;
                    desbloqObject();
                });

            }
            else {
                var lObjetoHab = [];
                var multiselectHab = $("#ID_HABILITACIONES").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoHab);
                multiselectHab.value([]);

                var lObjetoPrueba = [];
                var multiselectHab = $("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect");
                multiselectHab.setDataSource(lObjetoPrueba);
                multiselectHab.value([]);

            }

        }
    });

    $("#ID_HABILITACIONES").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"/*,
        change: function (e) {
            if ($("#ID_HABILITACIONES").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
                
            }

           

        }*/
    });

    $("#ID_TIPO_PRUEBA_SEGURIDADES").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains"/*,
        change: function (e) {
            if ($("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect").value().indexOf(0) >= 0) {
                this.value([0]);
                
            } 

        }*/
    });

    $("#btnRegistrarLista").click(function () {
        saveListaPS();
    });

    $("#btnRegRevision").click(function () {
        saveRevisionPS();
    });


});

function saveListaPS() {

    if (validListaPS()) {

        var T_GENM_LISTA_PRUEBA_SEGURIDAD = {
            XID_LISTA_PRUEBA_SEGURIDAD: $("#XID_LISTA_PRUEBA_SEGURIDAD").val().trim(),
            DESCRIPCION: $("#DESCRIPCION_LISTA").val().trim(),
            NOMBRE_LISTA: $("#NOMBRE_LISTA").val().trim(),
            XID_GIRO: $("#ID_GIROS").data("kendoMultiSelect").value().join(),
            XID_HABILITACION: $("#ID_HABILITACIONES").data("kendoMultiSelect").value().join(),
            XID_TIPO_PRUEBA_SEGURIDAD: $("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect").value().join(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            REVISION: $("#REVISION").val(),
            FECHA_REVISION: $("#FECHA_REVISION").val()
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ListaPruebaSeguridad/SaveListaPS',
            type: 'POST',
            data: JSON.stringify({ objListaPS: T_GENM_LISTA_PRUEBA_SEGURIDAD }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridListaPS();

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

function validListaPS() {
    $(".valError").removeClass("valError");
    var objData = [];
    var flg = true;


    if ($("#DESCRIPCION_LISTA").val().trim() == "") {
        flg = false;
        objData.push({ "DESCRIPCION_LISTA": [{ ErrorMessage: "Debe ingresar el código" }] })
    }

    if ($("#NOMBRE_LISTA").val().trim() == "") {
        flg = false;
        objData.push({ "NOMBRE_LISTA": [{ ErrorMessage: "Debe ingresar el nombre de la lista" }] })
    }

    if ($("#REVISION").val().trim() == "") {
        flg = false;
        objData.push({ "REVISION": [{ ErrorMessage: "Debe ingresar el número de la revisión" }] })
    }

    if ($("#FECHA_REVISION").data("kendoDatePicker").value() == null) {
        flg = false;
        $("#FECHA_REVISION").parents("span").addClass("valError");
        objData.push({ "txtFechaIni": [{ ErrorMessage: "Debe ingresar una fecha de revisión" }] })
    }

    if ($("#ID_GIROS").data("kendoMultiSelect").value() == null || $("#ID_GIROS").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_GIROS_taglist ID_GIROS_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_GIROS": [{ ErrorMessage: "Debe seleccionar un giro" }] })
    }

    if ($("#ID_HABILITACIONES").data("kendoMultiSelect").value() == null || $("#ID_HABILITACIONES").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_HABILITACIONES_taglist ID_HABILITACIONES_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_HABILITACIONES": [{ ErrorMessage: "Debe seleccionar una habilitación" }] })
    }

    if ($("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect").value() == null || $("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect").value() == "") {
        flg = false;
        $('[aria-owns="ID_TIPO_PRUEBA_SEGURIDADES_taglist ID_TIPO_PRUEBA_SEGURIDADES_listbox"]').parent("div").addClass("valError");
        objData.push({ "ID_TIPO_PRUEBA_SEGURIDADES": [{ ErrorMessage: "Debe seleccionar un tipo de prueba de seguridad" }] })
    }

    if (flg) {
        $("#divError").hide();
    }
    else {
        $("#divError").html('<strong>No se puede grabar</strong><ul id="ulListaError"></ul>');
        errorAddJS("divError", "ulListaError", objData)
    }

    return flg;
}

function saveRevisionPS() {

    if (validListaPS()) {

        var T_GENM_LISTA_PRUEBA_SEGURIDAD = {
            XID_LISTA_PRUEBA_SEGURIDAD: $("#XID_LISTA_PRUEBA_SEGURIDAD").val().trim(),
            DESCRIPCION: $("#DESCRIPCION_LISTA").val().trim(),
            NOMBRE_LISTA: $("#NOMBRE_LISTA").val().trim(),
            XID_GIRO: $("#ID_GIROS").data("kendoMultiSelect").value().join(),
            XID_HABILITACION: $("#ID_HABILITACIONES").data("kendoMultiSelect").value().join(),
            XID_TIPO_PRUEBA_SEGURIDAD: $("#ID_TIPO_PRUEBA_SEGURIDADES").data("kendoMultiSelect").value().join(),
            FLG_ESTADO: $('#FLG_ESTADO').is(':checked') == true ? true : false,
            REVISION: $("#REVISION").val(),
            FECHA_REVISION: $("#FECHA_REVISION").val()
        }


        $.ajax({
            datatype: 'json',
            contentType: "application/json",
            url: '/ListaPruebaSeguridad/SaveRevisionPS',
            type: 'POST',
            data: JSON.stringify({ objListaPS: T_GENM_LISTA_PRUEBA_SEGURIDAD }),
            beforeSend: function () {
                bloquoteObject();
            },
            success: function (data) {

                console.log(data);
                if (!data.rpta) {
                    errorAddModelo("divError", "ulListaError", data.errores);
                } else {

                    $("#contenedor").modal('hide');
                    cargarGridListaPS();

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