const tokenKey = 'schoolerp.accessToken';
const permissionsKey = 'schoolerp.permissions';
type TokenContext = { tenantId?:string; schoolId?:string; campusId?:string };
function context():TokenContext {
  const token=localStorage.getItem(tokenKey);
  if(!token)return {};
  try {
    const payload=token.split('.')[1];
    if(!payload)return {};
    const normalized=payload.replace(/-/g,'+').replace(/_/g,'/').padEnd(Math.ceil(payload.length/4)*4,'=');
    const claims=JSON.parse(atob(normalized)) as Record<string,unknown>;
    const value=(name:string)=>typeof claims[name]==='string'?claims[name] as string:undefined;
    return {tenantId:value('tenant_id'),schoolId:value('school_id'),campusId:value('campus_id')};
  } catch { return {}; }
}
export const session = {
  token:()=>localStorage.getItem(tokenKey),
  context,
  hasTenantContext:()=>Boolean(context().tenantId),
  isPlatformUser:()=>Boolean(localStorage.getItem(tokenKey))&&!context().tenantId,
  permissions:()=>{ try { return JSON.parse(localStorage.getItem(permissionsKey) ?? '[]') as string[]; } catch { return []; } },
  hasPermission:(permission:string)=>session.permissions().includes(permission),
  save:(token:string, permissions:string[])=>{localStorage.setItem(tokenKey,token);localStorage.setItem(permissionsKey,JSON.stringify(permissions));},
  clear:()=>{localStorage.removeItem(tokenKey);localStorage.removeItem(permissionsKey);}
};
