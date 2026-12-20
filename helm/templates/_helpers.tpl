{{/*
Nombre base del chart
*/}}
{{- define "bootcamp.name" -}}
{{- default .Chart.Name .Values.nameOverride | trunc 63 | trimSuffix "-" }}
{{- end }}

{{/*
Nombre completo del release
*/}}
{{- define "bootcamp.fullname" -}}
{{- if .Values.fullnameOverride }}
{{- .Values.fullnameOverride | trunc 63 | trimSuffix "-" }}
{{- else }}
{{- $name := default .Chart.Name .Values.nameOverride }}
{{- if contains $name .Release.Name }}
{{- .Release.Name | trunc 63 | trimSuffix "-" }}
{{- else }}
{{- printf "%s-%s" .Release.Name $name | trunc 63 | trimSuffix "-" }}
{{- end }}
{{- end }}
{{- end }}

{{/*
Nombre y versión del chart para etiquetas
*/}}
{{- define "bootcamp.chart" -}}
{{- printf "%s-%s" .Chart.Name .Chart.Version | replace "+" "_" | trunc 63 | trimSuffix "-" }}
{{- end }}

{{/*
Etiquetas comunes recomendadas por Kubernetes
*/}}
{{- define "bootcamp.labels" -}}
helm.sh/chart: {{ include "bootcamp.chart" . }}
app.kubernetes.io/managed-by: {{ .Release.Service }}
app.kubernetes.io/part-of: {{ include "bootcamp.name" . }}
app.kubernetes.io/version: {{ .Chart.AppVersion | quote }}
{{- end }}

{{/*
Etiquetas selectoras por componente
Uso: include "bootcamp.selectorLabels" (dict "root" . "component" "api")
*/}}
{{- define "bootcamp.selectorLabels" -}}
app.kubernetes.io/name: {{ include "bootcamp.name" .root }}
app.kubernetes.io/instance: {{ .root.Release.Name }}
app.kubernetes.io/component: {{ .component }}
{{- end }}

{{/*
Host interno de PostgreSQL
*/}}
{{- define "bootcamp.postgresHost" -}}
{{- if .Values.postgres.enabled }}
{{- printf "%s-postgres" (include "bootcamp.fullname" .) }}
{{- else }}
{{- .Values.postgres.externalHost }}
{{- end }}
{{- end }}

{{/*
URL interna de ingesta de Seq
*/}}
{{- define "bootcamp.seqUrl" -}}
{{- if .Values.seq.enabled }}
{{- printf "http://%s-seq:%v" (include "bootcamp.fullname" .) .Values.seq.service.ingestionPort }}
{{- else }}
{{- .Values.api.externalSeqUrl }}
{{- end }}
{{- end }}
