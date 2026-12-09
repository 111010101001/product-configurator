import { useState, useEffect } from 'react';
import { api, type ProductSummary } from './api/client'
import {useProducts} from './hooks/loadState'

function App() {

  const products = useProducts()

  if (products.status === 'error') return <p>Could not load products: {products.message}</p>
  
  return <ul>{products.data.map(prod => <li key={prod.id}>{prod.id},{prod.name},{prod.basePrice}</li>)}</ul>
}

export default App