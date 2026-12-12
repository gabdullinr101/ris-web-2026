import { send, unwrap } from './http'

// GET /api/halls - справочник залов для выпадающего списка и фильтра
export async function getHalls() {
  return unwrap(await send('GET', '/api/halls'))
}
