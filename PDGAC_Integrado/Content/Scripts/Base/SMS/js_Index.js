$(function () {
    
    $("#XID_COORDINACION_TECNICA").css("width", "100%").kendoComboBox({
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
                if ($.trim($("#XID_COORDINACION_TECNICA").data("kendoComboBox").value()) != "" && $("#XID_COORDINACION_TECNICA").data("kendoComboBox").value() != null) {

                    $.ajax({
                        datatype: 'json',
                        url: '/SMS/GetInspector',
                        type: 'POST',
                        contentType: "application/json",
                        data: JSON.stringify({
                            Id_Coordinacion_Tecnica: $.trim($("#XID_COORDINACION_TECNICA").data("kendoComboBox").value())
                        }),
                        beforeSend: function () {
                            bloquoteObject();
                        },
                        success: function (data) {

                            if (!data.rpta) {
                                errorAddModelo("divErrorDatosEvaluacion", "ulListaErrorDatosEvaluacion", data.errores);
                            } else {
                                var l_T_GENM_INSPECTOR = data.data;
                                console.log(l_T_GENM_INSPECTOR);
                                var lObjeto = [];
                                var multiselect = $("#l_T_Genm_Inspector_Id").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);


                                $.each(l_T_GENM_INSPECTOR, function (index, value) {
                                    var Objeto = {
                                        value: value.ID_INSPECTOR,
                                        text: value.XNOMBRECOMPLETO_INSPECTOR
                                    }
                                    lObjeto.push(Objeto);
                                });

                                multiselect = $("#l_T_Genm_Inspector_Id").data("kendoMultiSelect");
                                multiselect.setDataSource(lObjeto);
                                multiselect.value([]);
                                console.log(lObjeto);
                                


                            }
                            desbloqObject();

                        }
                    }).fail(function (jqxhr, textStatus, error) {
                        var err = textStatus + ', ' + error;
                        desbloqObject();
                    });


                } else {
                    var lObjeto = [];
                    var multiselect = $("#l_T_Genm_Inspector_Id").data("kendoMultiSelect");
                    multiselect.setDataSource(lObjeto);
                    multiselect.value([]);
                }
            }
        }
    });

    $("#XID_PERSONA_JURIDICA").css("width", "100%").kendoComboBox({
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

    $("#FECHA_EVALUACION").css("width", "100%").kendoDatePicker();

    $("#l_T_Genm_Inspector_Id").kendoMultiSelect({
        dataTextField: "text",
        dataValueField: "value",
        filter: "contains",
        change: function (e) {
            if ($("#l_T_Genm_Inspector_Id").data("kendoMultiSelect").value().indexOf("0") >= 0) {
                this.value([0]);

            }

        }
    });

});