<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform">
<xsl:output omit-xml-declaration="yes"/>
<xsl:template match="@*|node()">
	<xsl:copy>
		<xsl:apply-templates select="@*|node()"/>
	</xsl:copy>
</xsl:template>
	<xsl:template match="string[@id='str_liege_title.battania']"/>
	<xsl:template match="string[@id='str_liege_title.empire']"/>
	<xsl:template match="string[@id='str_liege_title.vlandia']"/>
	<xsl:template match="string[@id='str_liege_title.sturgia']"/>
	<xsl:template match="string[@id='str_liege_title.khuzait']"/>
	<xsl:template match="string[@id='str_liege_title.aserai']"/>
	<xsl:template match="string[@id='str_liege_title_female.battania']"/>
	<xsl:template match="string[@id='str_liege_title_female.aserai']"/>
	<xsl:template match="string[@id='str_liege_title_female.khuzait']"/>
	<xsl:template match="string[@id='str_liege_title_female.sturgia']"/>
	<xsl:template match="string[@id='str_liege_title_female.vlandia']"/>
	<xsl:template match="string[@id='str_liege_title_female.empire']"/>
</xsl:stylesheet>
