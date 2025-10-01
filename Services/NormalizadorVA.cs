using System.Text;
using System.Text.RegularExpressions;

namespace AsistMedAPI.Services
{
    /// <summary>
    /// Normaliza el texto libre del médico a una etiqueta canónica EXACTA del dataset (cobertura 100%)
    /// y además soporta sinónimos/variantes mediante reglas.
    /// </summary>
    public static class NormalizadorVA
    {
        // Etiqueta segura por defecto si no hay match
        public const string DefaultCanonica = "Sin molestias digestivas ni signos de alarma";

        // Mapa COMPLETO: clave = texto normalizado (minúsculas, sin tildes, sin signos), valor = etiqueta EXACTA (tal como está en el dataset)
       public static readonly Dictionary<string, string> MAP_FULL = new Dictionary<string, string>
{
    ["agruras con picante"] = "agruras con picante",
    ["antecedente de erge"] = "Antecedente de ERGE",
    ["antecedente de erge con dieta alta en ultraprocesados"] = "Antecedente de ERGE con dieta alta en ultraprocesados",
    ["antecedente de ergre persistente"] = "Antecedente de ergre persistente",
    ["antecedente persistente de erge con imc elevado"] = "Antecedente persistente de ERGE con IMC elevado",
    ["arco del cuerpo"] = "arco del cuerpo",
    ["ardor al inclinarse"] = "ardor al inclinarse",
    ["ardor con alcohol"] = "ardor con alcohol",
    ["ardor con cafe"] = "ardor con cafe",
    ["ardor con menta"] = "ardor con menta",
    ["ardor matutino"] = "ardor matutino",
    ["ardor nocturno"] = "ardor nocturno",
    ["ardor persistente"] = "ardor persistente",
    ["ardor que despierta"] = "ardor que despierta",
    ["ardor retroesternal"] = "ardor retroesternal",
    ["ardor tras chocolate"] = "ardor tras chocolate",
    ["ardor tras comidas grasas"] = "ardor tras comidas grasas",
    ["ardor tras picante"] = "ardor tras picante",
    ["bebe lactante"] = "Bebe lactante",
    ["boca amarga al despertar"] = "boca amarga al despertar",
    ["control clinico digestivo con perdida ponderal y reflujo"] = "Control clínico digestivo con pérdida ponderal y reflujo",
    ["control digestivo con signos clinicos leves y alimentacion inadecuada"] = "Control digestivo con signos clínicos leves y alimentación inadecuada",
    ["control glicemico alterado con dolor toracico bajo"] = "Control glicémico alterado con dolor torácico bajo",
    ["control por fiebre"] = "Control por fiebre",
    ["descartar sangrado leve"] = "descartar sangrado leve",
    ["deshidratacion leve"] = "Deshidratación leve",
    ["diarrea con fiebre"] = "Diarrea con fiebre",
    ["digestion lenta con reflujo y signos vitales compensados"] = "Digestión lenta con reflujo y signos vitales compensados",
    ["digestivo con fiebre"] = "digestivo con fiebre",
    ["digestivo leve"] = "digestivo leve",
    ["digestivo no grave"] = "digestivo no grave",
    ["digestivo recurrente"] = "digestivo recurrente",
    ["digestivo simple"] = "digestivo simple",
    ["digestivo sin fiebre"] = "digestivo sin fiebre",
    ["disfagia intermitente"] = "disfagia intermitente",
    ["disfagia leve"] = "disfagia leve",
    ["dispepsia abdominal leve"] = "dispepsia abdominal leve",
    ["dispepsia con dolor localizado y signos de inflamacion"] = "dispepsia con dolor localizado y signos de inflamación",
    ["dispepsia con signos clinicos e historial de perdida de peso"] = "dispepsia con signos clínicos e historial de pérdida de peso",
    ["dispepsia funcional sin fiebre"] = "Dispepsia funcional sin fiebre",
    ["dispepsia leve"] = "dispepsia leve",
    ["dispepsia leve con reflujo leve"] = "dispepsia leve con reflujo leve",
    ["dispepsia leve con signos de reflujo"] = "dispepsia leve con signos de reflujo",
    ["dispepsia leve con signos vitales alterados"] = "dispepsia leve con signos vitales alterados",
    ["distension abdominal leve"] = "distension abdominal leve",
    ["distension digestiva leve"] = "distension digestiva leve",
    ["distension e hipogastralgia con antecedentes digestivos"] = "Distensión e hipogastralgia con antecedentes digestivos",
    ["dolor abdominal"] = "Dolor abdominal",
    ["dolor abdominal con reflujo activo y signos clinicos compatibles"] = "Dolor abdominal con reflujo activo y signos clínicos compatibles",
    ["dolor abdominal con taquicardia y signos clinicos relevantes"] = "Dolor abdominal con taquicardia y signos clínicos relevantes",
    ["dolor abdominal difuso leve postprandial"] = "Dolor abdominal difuso leve postprandial",
    ["dolor abdominal difuso y malestar postprandial sin signos de alarma"] = "Dolor abdominal difuso y malestar postprandial sin signos de alarma",
    ["dolor abdominal leve"] = "dolor abdominal leve",
    ["dolor abdominal severo con signos clinicos importantes"] = "Dolor abdominal severo con signos clínicos importantes",
    ["dolor agudo con signos y sintomas severos"] = "Dolor agudo con signos y síntomas severos",
    ["dolor central y fiebre con vomitos sugieren infeccion activa"] = "Dolor central y fiebre con vómitos sugieren infección activa",
    ["dolor con fiebre persistente indica infeccion digestiva"] = "Dolor con fiebre persistente indica infección digestiva",
    ["dolor controlado"] = "Dolor controlado",
    ["dolor difuso con deficiencia nutricional"] = "Dolor difuso con deficiencia nutricional",
    ["dolor difuso con signos clinicos de alarma digestiva"] = "Dolor difuso con signos clínicos de alarma digestiva",
    ["dolor digestivo"] = "Dolor digestivo",
    ["dolor digestivo agudo en hipogastrio"] = "Dolor digestivo agudo en hipogastrio",
    ["dolor en epigastrio"] = "Dolor en epigastrio",
    ["dolor en fosa derecha con sangrado"] = "Dolor en fosa derecha con sangrado",
    ["dolor en fosa derecha con signos cronicos"] = "Dolor en fosa derecha con signos crónicos",
    ["dolor en hipogastrio"] = "Dolor en hipogastrio",
    ["dolor epigastrico"] = "Dolor epigástrico",
    ["dolor epigastrico con alimentacion deficiente y signos digestivos"] = "Dolor epigástrico con alimentación deficiente y signos digestivos",
    ["dolor epigastrico con alimentacion inadecuada y signos digestivos"] = "Dolor epigástrico con alimentación inadecuada y signos digestivos",
    ["dolor epigastrico con bajo peso"] = "Dolor epigástrico con bajo peso",
    ["dolor epigastrico con fiebre leve sugiere afectacion gastrica"] = "Dolor epigástrico con fiebre leve sugiere afectación gástrica",
    ["dolor epigastrico con perdida progresiva"] = "Dolor epigástrico con pérdida progresiva",
    ["dolor epigastrico con reflujo persistente y alimentacion deficiente"] = "Dolor epigástrico con reflujo persistente y alimentación deficiente",
    ["dolor epigastrico con riesgo nutricional"] = "Dolor epigástrico con riesgo nutricional",
    ["dolor epigastrico con signos vitales alterados"] = "Dolor epigástrico con signos vitales alterados",
    ["dolor epigastrico con signos vitales alterados y dieta pobre"] = "Dolor epigástrico con signos vitales alterados y dieta pobre",
    ["dolor epigastrico difuso"] = "Dolor epigástrico difuso",
    ["dolor epigastrico leve"] = "Dolor epigástrico leve",
    ["dolor epigastrico leve asociado a comidas copiosas"] = "Dolor epigástrico leve asociado a comidas copiosas",
    ["dolor epigastrico nocturno"] = "dolor epigastrico nocturno",
    ["dolor epigastrico posprandial"] = "dolor epigastrico posprandial",
    ["dolor epigastrico recurrente"] = "dolor epigastrico recurrente",
    ["dolor epigastrico recurrente con hiperglucemia leve"] = "Dolor epigástrico recurrente con hiperglucemia leve",
    ["dolor esternal frecuente con alimentacion inadecuada"] = "Dolor esternal frecuente con alimentación inadecuada",
    ["dolor hipogastrico con perdida de peso"] = "Dolor hipogástrico con pérdida de peso",
    ["dolor hipogastrico febril sugiere cuadro enterico leve"] = "Dolor hipogástrico febril sugiere cuadro entérico leve",
    ["dolor hipogastrico persistente"] = "Dolor hipogástrico persistente",
    ["dolor intestinal con presion baja"] = "Dolor intestinal con presión baja",
    ["dolor leve sin fiebre sugiere proceso digestivo compensado"] = "Dolor leve sin fiebre sugiere proceso digestivo compensado",
    ["dolor periumbilical leve"] = "Dolor periumbilical leve",
    ["dolor persistente"] = "Dolor persistente",
    ["dolor persistente leve"] = "Dolor persistente leve",
    ["dolor recurrente"] = "Dolor recurrente",
    ["dolor retroesternal con consumo elevado de ultraprocesados"] = "Dolor retroesternal con consumo elevado de ultraprocesados",
    ["dolor retroesternal urente"] = "dolor retroesternal urente",
    ["dolor toracico no cardiaco"] = "dolor toracico no cardiaco",
    ["dolor toracico urente"] = "dolor toracico urente",
    ["dolor urente retroesternal"] = "dolor urente retroesternal",
    ["dolor y nauseas"] = "Dolor y náuseas",
    ["epigastralgia leve, sin vomitos ni diarrea"] = "Epigastralgia leve, sin vómitos ni diarrea",
    ["epigastrio con nauseas"] = "Epigastrio con náuseas",
    ["epigastrio dolor leve"] = "Epigastrio dolor leve",
    ["epigastrio leve dolor"] = "Epigastrio leve dolor",
    ["epigastrio sin cambios"] = "Epigastrio sin cambios",
    ["epigastrio sin fiebre"] = "Epigastrio sin fiebre",
    ["erge cronico con molestias frecuentes"] = "ERGE crónico con molestias frecuentes",
    ["eructos excesivos"] = "eructos excesivos",
    ["eructos frecuentes"] = "eructos frecuentes",
    ["eructos postprandiales"] = "eructos postprandiales",
    ["escupe leche acida"] = "escupe leche acida",
    ["evaluar fiebre aguda"] = "Evaluar fiebre aguda",
    ["evaluar funcion intestinal"] = "Evaluar función intestinal",
    ["evaluar posible sangrado"] = "evaluar posible sangrado",
    ["evaluar proceso infeccioso"] = "evaluar proceso infeccioso",
    ["evaluar sangrado"] = "Evaluar sangrado",
    ["evaluar sangrado digestivo"] = "Evaluar sangrado digestivo",
    ["evaluar taquicardia y sintomas asociados"] = "Evaluar taquicardia y síntomas asociados",
    ["evaluar vomitos"] = "Evaluar vómitos",
    ["fatiga con presion alta y reflujo"] = "Fatiga con presión alta y reflujo",
    ["fatiga con signos normales posible dispepsia"] = "Fatiga con signos normales posible dispepsia",
    ["fatiga cronica"] = "Fatiga crónica",
    ["fatiga digestiva con antecedentes clinicos y signos de reflujo"] = "Fatiga digestiva con antecedentes clínicos y signos de reflujo",
    ["fatiga digestiva con perdida de peso y sintomas retroesternales"] = "Fatiga digestiva con pérdida de peso y síntomas retroesternales",
    ["fatiga digestiva con signos de reflujo en paciente joven"] = "Fatiga digestiva con signos de reflujo en paciente joven",
    ["fatiga digestiva con signos inflamatorios y reflujo evidente"] = "Fatiga digestiva con signos inflamatorios y reflujo evidente",
    ["fatiga digestiva con signos vitales estables y reflujo"] = "Fatiga digestiva con signos vitales estables y reflujo",
    ["fatiga digestiva leve"] = "fatiga digestiva leve",
    ["fatiga frecuente con historial de reflujo"] = "Fatiga frecuente con historial de reflujo",
    ["fatiga leve con reflujo y consumo elevado de procesados"] = "Fatiga leve con reflujo y consumo elevado de procesados",
    ["fatiga y nauseas"] = "Fatiga y náuseas",
    ["fatiga y vomito"] = "fatiga y vomito",
    ["fiebre e hiporexia sin comorbilidades sugieren afectacion digestiva"] = "Fiebre e hiporexia sin comorbilidades sugieren afectación digestiva",
    ["fiebre leve"] = "fiebre leve",
    ["fiebre leve y distension abdominal sugieren cuadro gastrico"] = "Fiebre leve y distensión abdominal sugieren cuadro gástrico",
    ["fiebre persistente"] = "Fiebre persistente",
    ["fiebre presente"] = "fiebre presente",
    ["fiebre y antecedentes digestivos indican posible infeccion"] = "Fiebre y antecedentes digestivos indican posible infección",
    ["fiebre y distension con dolor abdominal indican cuadro infeccioso"] = "Fiebre y distensión con dolor abdominal indican cuadro infeccioso",
    ["fiebre y dolor bajo sugiere infeccion digestiva leve"] = "Fiebre y dolor bajo sugiere infección digestiva leve",
    ["fiebre y dolor central con vomitos indica gastroenteritis"] = "Fiebre y dolor central con vómitos indica gastroenteritis",
    ["fiebre y dolor difuso con riesgo infeccioso"] = "Fiebre y dolor difuso con riesgo infeccioso",
    ["fiebre y dolor difuso con signos nutricionales en joven"] = "Fiebre y dolor difuso con signos nutricionales en joven",
    ["fiebre y dolor epigastrico en adulto mayor requiere evaluacion"] = "Fiebre y dolor epigástrico en adulto mayor requiere evaluación",
    ["fiebre y dolor epigastrico sugieren proceso infeccioso leve"] = "Fiebre y dolor epigástrico sugieren proceso infeccioso leve",
    ["fiebre y signos digestivos en paciente de edad avanzada"] = "Fiebre y signos digestivos en paciente de edad avanzada",
    ["fiebre y sintomas digestivos con deficiencia sugieren afectacion"] = "Fiebre y síntomas digestivos con deficiencia sugieren afectación",
    ["fiebre y sintomas digestivos intensos requieren control"] = "Fiebre y síntomas digestivos intensos requieren control",
    ["fiebre y vomito"] = "fiebre y vomito",
    ["fiebre y vomitos"] = "Fiebre y vómitos",
    ["gastrointestinal leve"] = "gastrointestinal leve",
    ["globo faringeo"] = "globo faringeo",
    ["globo faringeo persistente"] = "globo faringeo persistente",
    ["hiperglucemia leve con antecedentes gastricos"] = "Hiperglucemia leve con antecedentes gástricos",
    ["hiperglucemia leve con signos de erge activo y malestar abdominal"] = "Hiperglucemia leve con signos de ERGE activo y malestar abdominal",
    ["hipo recurrente"] = "hipo recurrente",
    ["hipogastrio con molestias"] = "Hipogastrio con molestias",
    ["hipogastrio sin fiebre"] = "Hipogastrio sin fiebre",
    ["hipogastrio, nauseas leves"] = "Hipogastrio, náuseas leves",
    ["imc alto con taquicardia sin sintomas digestivos"] = "IMC alto con taquicardia sin síntomas digestivos",
    ["imc bajo con taquicardia leve"] = "IMC bajo con taquicardia leve",
    ["imc elevado con antecedentes mixtos"] = "IMC elevado con antecedentes mixtos",
    ["imc elevado con mal control glicemico y erge activo"] = "IMC elevado con mal control glicémico y ERGE activo",
    ["infeccion digestiva"] = "Infección digestiva",
    ["infeccion posible"] = "Infección posible",
    ["infeccion presente"] = "Infeccion presente",
    ["inflamacion intestinal"] = "Inflamación intestinal",
    ["irritabilidad tras tomas"] = "irritabilidad tras tomas",
    ["leve dispepsia"] = "leve dispepsia",
    ["leve dolor digestivo"] = "leve dolor digestivo",
    ["llanto al acostarlo"] = "llanto al acostarlo",
    ["llanto postprandial"] = "llanto postprandial",
    ["mal aliento"] = "mal aliento",
    ["mal sabor acido"] = "mal sabor acido",
    ["mal sabor amargo"] = "mal sabor amargo",
    ["malestar abdominal cronico con signos vitales compensados"] = "Malestar abdominal crónico con signos vitales compensados",
    ["malestar abdominal hipogastrico con compromiso digestivo cronico"] = "Malestar abdominal hipogástrico con compromiso digestivo crónico",
    ["malestar digestivo con perdida de peso en adulto mayor"] = "Malestar digestivo con pérdida de peso en adulto mayor",
    ["malestar digestivo con reflujo activo y perdida ponderal reciente"] = "Malestar digestivo con reflujo activo y pérdida ponderal reciente",
    ["malestar digestivo con signos clinicos estables y reflujo"] = "Malestar digestivo con signos clínicos estables y reflujo",
    ["malestar digestivo con signos de reflujo y antecedentes clinicos"] = "Malestar digestivo con signos de reflujo y antecedentes clínicos",
    ["malestar digestivo general sin foco claro"] = "Malestar digestivo general sin foco claro",
    ["malestar digestivo y perdida de peso"] = "Malestar digestivo y pérdida de peso",
    ["malestar epigastrico con antecedentes y signos de reflujo"] = "Malestar epigástrico con antecedentes y signos de reflujo",
    ["malestar epigastrico con reflujo y consumo elevado de procesados"] = "Malestar epigástrico con reflujo y consumo elevado de procesados",
    ["malestar epigastrico recurrente, asociado a estres"] = "Malestar epigástrico recurrente, asociado a estrés",
    ["nauseas matutinas"] = "nauseas matutinas",
    ["nauseas posprandiales"] = "nauseas posprandiales",
    ["nauseas postprandiales"] = "nauseas postprandiales",
    ["nauseas sin fiebre"] = "Náuseas sin fiebre",
    ["nino con fiebre y vomitos sugiere infeccion aguda"] = "Niño con fiebre y vómitos sugiere infección aguda",
    ["obesidad con signos de hemorroides"] = "Obesidad con signos de hemorroides",
    ["obesidad sugerir control dietetico"] = "Obesidad sugerir control dietetico",
    ["obesidad y sangrado digestivo cronico"] = "Obesidad y sangrado digestivo crónico",
    ["obseidad"] = "Obseidad",
    ["odinofagia leve"] = "odinofagia leve",
    ["paciente adulto con sobrepeso"] = "Paciente adulto con sobrepeso",
    ["paciente con sobrepeso, con sintomas de dolor"] = "Paciente con sobrepeso, con sintomas de dolor",
    ["paciente estable con reflujo persistente"] = "Paciente estable con reflujo persistente",
    ["paciente sintomatico con signos digestivos recurrentes"] = "Paciente sintomático con signos digestivos recurrentes",
    ["perdida de peso con signos intestinales"] = "Pérdida de peso con signos intestinales",
    ["perdida de peso con sintomas estomacales"] = "Pérdida de peso con síntomas estomacales",
    ["periumbilical con gases"] = "Periumbilical con gases",
    ["periumbilical sin fiebre"] = "Periumbilical sin fiebre",
    ["periumbilical sin vomitos"] = "Periumbilical sin vómitos",
    ["pesadez gastrica tras ingesta grasa sin signos de alarma"] = "Pesadez gástrica tras ingesta grasa sin signos de alarma",
    ["pesadez posprandial"] = "pesadez posprandial",
    ["pirosis al agacharse"] = "pirosis al agacharse",
    ["pirosis al ejercicio"] = "pirosis al ejercicio",
    ["pirosis con alcohol"] = "pirosis con alcohol",
    ["pirosis con grasas"] = "pirosis con grasas",
    ["pirosis diaria"] = "pirosis diaria",
    ["pirosis nocturna"] = "pirosis nocturna",
    ["pirosis posprandial"] = "pirosis posprandial",
    ["plenitud abdominal recurrente sin signos de alarma"] = "Plenitud abdominal recurrente sin signos de alarma",
    ["plenitud posprandial recurrente sin vomitos"] = "Plenitud posprandial recurrente sin vómitos",
    ["plenitud postprandial persistente sin sangrado"] = "Plenitud postprandial persistente sin sangrado",
    ["posible gastroenteritis"] = "Posible gastroenteritis",
    ["posible infeccion"] = "Posible infeccion",
    ["posible proceso agudo"] = "posible proceso agudo",
    ["presion normal pero sintomas gastricos continuos"] = "Presión normal pero síntomas gástricos continuos",
    ["proceso digestivo leve"] = "Proceso digestivo leve",
    ["proceso digestivo leve con control clinico y reflujo"] = "Proceso digestivo leve con control clínico y reflujo",
    ["proceso infeccioso"] = "Proceso infeccioso",
    ["proceso infeccioso activo"] = "Proceso infeccioso activo",
    ["proceso infeccioso agudo"] = "Proceso infeccioso agudo",
    ["proceso infeccioso con fiebre y signos de erge activos"] = "Proceso infeccioso con fiebre y signos de ERGE activos",
    ["proceso infeccioso digestivo con signos de alarma y fiebre"] = "Proceso infeccioso digestivo con signos de alarma y fiebre",
    ["proceso infeccioso digestivo en contexto de sintomas persistentes"] = "Proceso infeccioso digestivo en contexto de síntomas persistentes",
    ["rechazo del biberon"] = "rechazo del biberon",
    ["reflujo activo con signos vitales alterados y alimentacion inadecuada"] = "Reflujo activo con signos vitales alterados y alimentación inadecuada",
    ["reflujo activo con sintomas retroesternales y control medico sugerido"] = "Reflujo activo con síntomas retroesternales y control médico sugerido",
    ["reflujo al acostarse"] = "reflujo al acostarse",
    ["reflujo con dolor epigastrico y sintomas digestivos leves"] = "Reflujo con dolor epigástrico y síntomas digestivos leves",
    ["reflujo con fatiga y fc elevada"] = "Reflujo con fatiga y FC elevada",
    ["reflujo con fatiga y signos digestivos persistentes"] = "Reflujo con fatiga y signos digestivos persistentes",
    ["reflujo con fiebre"] = "Reflujo con fiebre",
    ["reflujo con perdida de peso en paciente con edad avanzada"] = "Reflujo con pérdida de peso en paciente con edad avanzada",
    ["reflujo con perdida de peso y sintomatologia abdominal leve"] = "Reflujo con pérdida de peso y sintomatología abdominal leve",
    ["reflujo confirmado leve"] = "Reflujo confirmado leve",
    ["reflujo cronico con signos clinicos estables y antecedentes claros"] = "Reflujo crónico con signos clínicos estables y antecedentes claros",
    ["reflujo digestivo leve"] = "reflujo digestivo leve",
    ["reflujo evidente"] = "reflujo evidente",
    ["reflujo leve"] = "reflujo leve",
    ["reflujo leve sin alteraciones"] = "Reflujo leve sin alteraciones",
    ["reflujo moderado con bajo apetito"] = "Reflujo moderado con bajo apetito",
    ["reflujo moderado con esfinter relajado y perdida ponderal"] = "Reflujo moderado con esfínter relajado y pérdida ponderal",
    ["reflujo moderado con perdida de peso y signos abdominales"] = "Reflujo moderado con pérdida de peso y signos abdominales",
    ["reflujo moderado con perdida ponderal y signos clinicos leves"] = "Reflujo moderado con pérdida ponderal y signos clínicos leves",
    ["reflujo moderado con signos vitales compensados y dieta inadecuada"] = "Reflujo moderado con signos vitales compensados y dieta inadecuada",
    ["reflujo moderado con signos vitales estables y control clinico"] = "Reflujo moderado con signos vitales estables y control clínico",
    ["reflujo nocturno"] = "reflujo nocturno",
    ["reflujo persistente con antecedentes digestivos y control clinico"] = "Reflujo persistente con antecedentes digestivos y control clínico",
    ["reflujo persistente con sintomas retroesternales y dieta deficiente"] = "Reflujo persistente con síntomas retroesternales y dieta deficiente",
    ["reflujo postprandial"] = "reflujo postprandial",
    ["reflujo presente"] = "Reflujo presente",
    ["reflujo retroesternal con antecedentes digestivos y dieta inadecuada"] = "Reflujo retroesternal con antecedentes digestivos y dieta inadecuada",
    ["reflujo retroesternal con signos digestivos leves"] = "Reflujo retroesternal con signos digestivos leves",
    ["reflujo sin otros sintomas relevantes"] = "Reflujo sin otros síntomas relevantes",
    ["regurgitacion acida"] = "regurgitacion acida",
    ["regurgitacion acida nocturna"] = "regurgitacion acida nocturna",
    ["regurgitacion nocturna"] = "regurgitacion nocturna",
    ["regurgitacion posbiberon"] = "regurgitacion posbiberon",
    ["regurgitacion postcena"] = "regurgitacion postcena",
    ["revisar alimentacion"] = "Revisar alimentación",
    ["riesgo infeccioso"] = "Riesgo infeccioso",
    ["riesgo infeccioso alto"] = "Riesgo infeccioso alto",
    ["ronquera al despertar"] = "ronquera al despertar",
    ["ronquera cronica"] = "ronquera cronica",
    ["ronquera cronica matutina"] = "ronquera cronica matutina",
    ["ronquera matutina"] = "ronquera matutina",
    ["ronquera vespertina"] = "ronquera vespertina",
    ["sabor amargo en boca"] = "sabor amargo en boca",
    ["sabor amargo persistente"] = "sabor amargo persistente",
    ["sensacion de digestion lenta, sin anemia"] = "Sensación de digestión lenta, sin anemia",
    ["sensacion de nudo"] = "sensacion de nudo",
    ["sensacion de saciedad temprana sin perdida de peso"] = "Sensación de saciedad temprana sin pérdida de peso",
    ["signos clinicos de erge con alimentacion inadecuada"] = "Signos clínicos de ERGE con alimentación inadecuada",
    ["signos clinicos de reflujo con alimentacion ultraprocesada"] = "Signos clínicos de reflujo con alimentación ultraprocesada",
    ["signos de reflujo con sintomas digestivos y control clinico sugerido"] = "Signos de reflujo con síntomas digestivos y control clínico sugerido",
    ["signos digestivos de riesgo con fiebre"] = "Signos digestivos de riesgo con fiebre",
    ["signos leves"] = "Signos leves",
    ["signos vitales normales"] = "Signos vitales normales",
    ["sin alteraciones"] = "Sin alteraciones",
    ["sin compromiso grave"] = "Sin compromiso grave",
    ["sin hallazgos gastro"] = "sin hallazgos gastro",
    ["sin hallazgos graves pero refiere molestias esternales"] = "Sin hallazgos graves pero refiere molestias esternales",
    ["sin molestias digestivas ni signos de alarma"] = "Sin molestias digestivas ni signos de alarma",
    ["sin signos criticos"] = "Sin signos críticos",
    ["sin signos graves"] = "Sin signos graves",
    ["sin signos severos"] = "Sin signos severos",
    ["sin sintomas gastro"] = "Sin sintomas gastro",
    ["sin sintomas mayores"] = "sin sintomas mayores",
    ["sin sintomas visibles"] = "Sin sintomas visibles",
    ["sintomas abdominales con dieta inadecuada y signos de erge"] = "Síntomas abdominales con dieta inadecuada y signos de ERGE",
    ["sintomas abdominales con dolor localizado y perdida ponderal"] = "Síntomas abdominales con dolor localizado y pérdida ponderal",
    ["sintomas abdominales persistentes con fiebre y riesgo alto"] = "Síntomas abdominales persistentes con fiebre y riesgo alto",
    ["sintomas agudos con signos de alarma"] = "Síntomas agudos con signos de alarma",
    ["sintomas agudos vomito"] = "Sintomas agudos vomito",
    ["sintomas de erge con reflujo y deficiencia nutricional"] = "Síntomas de ERGE con reflujo y deficiencia nutricional",
    ["sintomas de erge con signos vitales alterados y reflujo evidente"] = "Síntomas de ERGE con signos vitales alterados y reflujo evidente",
    ["sintomas de erge persistente con control clinico aceptable"] = "Síntomas de ERGE persistente con control clínico aceptable",
    ["sintomas digestivos"] = "sintomas digestivos",
    ["sintomas digestivos activos con signos clinicos moderados"] = "Síntomas digestivos activos con signos clínicos moderados",
    ["sintomas digestivos agudos con reflujo y signos de riesgo"] = "Síntomas digestivos agudos con reflujo y signos de riesgo",
    ["sintomas digestivos con alimentacion inapropiada y reflujo"] = "Síntomas digestivos con alimentación inapropiada y reflujo",
    ["sintomas digestivos con control clinico y signos vitales normales"] = "Síntomas digestivos con control clínico y signos vitales normales",
    ["sintomas digestivos con dolor abdominal y signos inflamatorios"] = "Síntomas digestivos con dolor abdominal y signos inflamatorios",
    ["sintomas digestivos con fiebre y distension relevante"] = "Síntomas digestivos con fiebre y distensión relevante",
    ["sintomas digestivos con hiperglucemia leve y signos abdominales"] = "Síntomas digestivos con hiperglucemia leve y signos abdominales",
    ["sintomas digestivos con perdida de peso y reflujo"] = "Síntomas digestivos con pérdida de peso y reflujo",
    ["sintomas digestivos con reflujo y deficiencia nutricional leve"] = "Síntomas digestivos con reflujo y deficiencia nutricional leve",
    ["sintomas digestivos con signos clinicos compensados y perdida leve"] = "Síntomas digestivos con signos clínicos compensados y pérdida leve",
    ["sintomas digestivos con signos clinicos estables y perdida leve"] = "Síntomas digestivos con signos clínicos estables y pérdida leve",
    ["sintomas digestivos cronicos con reflujo y fiebre leve"] = "Síntomas digestivos crónicos con reflujo y fiebre leve",
    ["sintomas digestivos leves con perdida de peso significativa"] = "Síntomas digestivos leves con pérdida de peso significativa",
    ["sintomas digestivos leves con reflujo y dieta deficiente"] = "Síntomas digestivos leves con reflujo y dieta deficiente",
    ["sintomas digestivos moderados con persistencia de malestar"] = "Síntomas digestivos moderados con persistencia de malestar",
    ["sintomas digestivos moderados con reflujo persistente"] = "Síntomas digestivos moderados con reflujo persistente",
    ["sintomas digestivos severos con fiebre y perdida de peso"] = "Síntomas digestivos severos con fiebre y pérdida de peso",
    ["sintomas gastrointestinales activos con perdida de peso progresiva"] = "Síntomas gastrointestinales activos con pérdida de peso progresiva",
    ["sintomas intestinales con infeccion probable"] = "Síntomas intestinales con infección probable",
    ["sintomas intestinales y signos vitales alterados"] = "Síntomas intestinales y signos vitales alterados",
    ["sintomas leves"] = "Síntomas leves",
    ["sintomas leves sin signos clinicos relevantes"] = "Síntomas leves sin signos clínicos relevantes",
    ["sintomas moderados"] = "Síntomas moderados",
    ["sintomas persistentes con reflujo y perdida ponderal"] = "Síntomas persistentes con reflujo y pérdida ponderal",
    ["sintomas persistentes con signos clinicos"] = "Síntomas persistentes con signos clínicos",
    ["sintomas persistentes de erge con historial digestivo amplio"] = "Síntomas persistentes de ERGE con historial digestivo amplio",
    ["sintomas persistentes de reflujo y antecedentes clinicos relevantes"] = "Síntomas persistentes de reflujo y antecedentes clínicos relevantes",
    ["sintomas retroesternales con control digestivo y dieta baja"] = "Síntomas retroesternales con control digestivo y dieta baja",
    ["sintomas retroesternales con signos clinicos leves"] = "Síntomas retroesternales con signos clínicos leves",
    ["sintomas retroesternales con signos de erge y mal vaciamiento"] = "Síntomas retroesternales con signos de ERGE y mal vaciamiento",
    ["sintomas retroesternales con signos vitales estables y reflujo"] = "Síntomas retroesternales con signos vitales estables y reflujo",
    ["sintomas severos con signos digestivos persistentes y reflujo cronico"] = "Síntomas severos con signos digestivos persistentes y reflujo crónico",
    ["sintomas toracicos bajos sin compromiso sistemico"] = "Síntomas torácicos bajos sin compromiso sistémico",
    ["sintomatologia digestiva leve y dieta deficiente"] = "Sintomatología digestiva leve y dieta deficiente",
    ["sintomatologia persistente y control glicemico leve"] = "Sintomatología persistente y control glicémico leve",
    ["sobrepeso con sintomas de reflujo altos"] = "Sobrepeso con síntomas de reflujo altos",
    ["sobrepeso con sintomas digestivos altos y reflujo"] = "Sobrepeso con síntomas digestivos altos y reflujo",
    ["sobrepeso y hipertension"] = "sobrepeso y hipertension",
    ["sospecha diarrea viral"] = "Sospecha diarrea viral",
    ["sueno interrumpido por reflujo"] = "sueno interrumpido por reflujo",
    ["taquicardia activa"] = "Taquicardia activa",
    ["taquicardia evidente"] = "Taquicardia evidente",
    ["tos al acostarse"] = "tos al acostarse",
    ["tos al decubito"] = "tos al decubito",
    ["tos al hablar"] = "tos al hablar",
    ["tos cronica nocturna"] = "tos cronica nocturna",
    ["tos cronica seca"] = "tos cronica seca",
    ["tos nocturna persistente"] = "tos nocturna persistente",
    ["tos posprandial"] = "tos posprandial",
    ["tos seca matutina"] = "tos seca matutina",
    ["tos tras alimentacion"] = "tos tras alimentacion",
    ["vomito leve continuo"] = "vomito leve continuo",
    ["vomito persistente"] = "vomito persistente",
    ["vomito persistente leve"] = "vomito persistente leve",
    ["vomito y fatiga"] = "vomito y fatiga",
    ["vomitos frecuentes"] = "Vómitos frecuentes",
    ["vomitos persistentes"] = "Vómitos persistentes",
    ["zona hipogastrica sensible"] = "Zona hipogástrica sensible",
    ["zona periumbilical activa"] = "Zona periumbilical activa",
};

        // Mapa de sinónimos/variantes frecuentes → etiqueta canónica (puedes ampliar)
        private static readonly Dictionary<string, string> MAP_ALIAS = new(StringComparer.OrdinalIgnoreCase)
        {
            ["dispepsia leve"] = "Dispepsia funcional sin fiebre",
            ["ardor retroesternal"] = "Reflujo leve sin alteraciones",
            ["pirosis posprandial"] = "Reflujo leve sin alteraciones",
            ["reflujo nocturno"] = "Reflujo leve sin alteraciones",
            ["sv normales"] = "Signos vitales normales",
            ["sin molestias"] = "Sin molestias digestivas ni signos de alarma",
            ["sin signos de alarma"] = "Sin molestias digestivas ni signos de alarma",
            ["estreñimiento leve sin sangrado"] = "Evaluar función intestinal",
            ["constipacion leve sin sangrado"] = "Evaluar función intestinal",
            ["sobrepeso + hta"] = "Sobrepeso y hipertensión"
        };

        // Reglas por palabras clave (regex) → etiqueta canónica
        private static readonly (string pattern, string canonica)[] RULES = new (string, string)[]
        {
            (@"\b(erge|reflujo|pirosis|agruras|ardor)\b", "Reflujo leve sin alteraciones"),
            (@"\b(epigastr|epigástr|epigastrico)\b", "Dolor epigástrico leve asociado a comidas copiosas"),
            (@"\bplenitud\b", "Plenitud posprandial persistente sin sangrado"),
            (@"\b(digesti[oó]n lenta|digest[ií]on lenta|lenta)\b", "Sensación de digestión lenta, sin anemia"),
            (@"\bdispepsia\b", "Dispepsia funcional sin fiebre"),
            (@"\b(bebe|bebé|lactante)\b", "Bebé lactante"),
            (@"\b(estre[nñ]imiento|constipaci[oó]n|diarr(é|e)a)\b", "Evaluar función intestinal"),
            (@"\b(sin molestias|sin signos de alarma|no digestivo)\b", "Sin molestias digestivas ni signos de alarma"),
            (@"\b(sobrepeso|imc alto|obeso|obesidad)\b", "Paciente adulto con sobrepeso"),
            (@"\b(hipertensi[oó]n|hta)\b", "Sobrepeso y hipertensión"),
            (@"\b(fatiga|cansancio)\b", "Fatiga con signos normales posible dispepsia"),
            (@"\b(dolor abdominal difuso|malestar postprandial)\b", "Dolor abdominal difuso y malestar postprandial sin signos de alarma"),
            (@"\b(signos vitales normales)\b", "Signos vitales normales"),
        };

        /// <summary>
        /// Devuelve la etiqueta canónica EXACTA del dataset para el texto ingresado.
        /// Si no hay match exacto por normalización, intenta alias, reglas y fuzzy.
        /// </summary>
        public static string Normalizar(string? textoLibre, double umbralFuzzy = 0.88)
        {
            if (string.IsNullOrWhiteSpace(textoLibre))
                return DefaultCanonica;

            var norm = NormalizarBasico(textoLibre);

            // 0) Cobertura 100%: si coincide con alguna etiqueta del dataset (normalizada), devolvemos la etiqueta EXACTA
            if (MAP_FULL.TryGetValue(norm, out var exact))
                return exact;

            // 1) Alias explícitos
            if (MAP_ALIAS.TryGetValue(norm, out var aliasCanon))
                return aliasCanon;

            // 2) Reglas por palabras clave (regex)
            foreach (var (pattern, canon) in RULES)
                if (Regex.IsMatch(norm, pattern))
                    return canon;

            // 3) Búsqueda por "contiene" sobre MAP_FULL (ayuda con frases largas)
            foreach (var kv in MAP_FULL.OrderByDescending(k => k.Key.Length))
                if (norm.Contains(kv.Key))
                    return kv.Value;

            // 4) Fuzzy contra claves del dataset
            var best = MAP_FULL.Keys
                .Select(k => new { k, s = Similaridad(norm, k) })
                .OrderByDescending(x => x.s)
                .FirstOrDefault();

            if (best != null && best.s >= umbralFuzzy)
                return MAP_FULL[best.k];

            // 5) Fallback seguro
            return DefaultCanonica;
        }

        // ---------- helpers ----------
        private static string NormalizarBasico(string s)
        {
            var sinTilde = QuitarTildes(s).ToLowerInvariant();
            var sb = new StringBuilder(sinTilde.Length);
            bool prevSpace = false;

            foreach (var ch in sinTilde)
            {
                if (char.IsLetterOrDigit(ch) || ch == ' ')
                {
                    if (ch == ' ')
                    {
                        if (!prevSpace) { sb.Append(' '); prevSpace = true; }
                    }
                    else { sb.Append(ch); prevSpace = false; }
                }
            }
            return sb.ToString().Trim();
        }

        private static string QuitarTildes(string text)
        {
            var norm = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in norm)
            {
                var cat = System.Globalization.CharUnicodeInfo.GetUnicodeCategory(c);
                if (cat != System.Globalization.UnicodeCategory.NonSpacingMark) sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private static double Similaridad(string a, string b)
        {
            if (a == b) return 1.0;
            int dist = Levenshtein(a, b);
            int maxLen = Math.Max(a.Length, b.Length);
            return maxLen == 0 ? 1.0 : 1.0 - (double)dist / maxLen;
        }

        private static int Levenshtein(string a, string b)
        {
            int n = a.Length, m = b.Length;
            var dp = new int[n + 1, m + 1];
            for (int i = 0; i <= n; i++) dp[i, 0] = i;
            for (int j = 0; j <= m; j++) dp[0, j] = j;

            for (int i = 1; i <= n; i++)
                for (int j = 1; j <= m; j++)
                {
                    int cost = (a[i - 1] == b[j - 1]) ? 0 : 1;
                    dp[i, j] = Math.Min(
                        Math.Min(dp[i - 1, j] + 1, dp[i, j - 1] + 1),
                        dp[i - 1, j - 1] + cost);
                }
            return dp[n, m];
        }

        // Catálogo completo de etiquetas del dataset (únicas, para el front)
        public static IEnumerable<string> CatalogoCanonico()
            => MAP_FULL.Values.Distinct().OrderBy(x => x);
    }
}
